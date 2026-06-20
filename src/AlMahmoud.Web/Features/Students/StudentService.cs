using AlMahmoud.Data;
using AlMahmoud.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace AlMahmoud.Web.Features.Students;

public class StudentService(IDbContextFactory<AppDbContext> factory, IMemoryCache cache)
{
    private static readonly TimeSpan AcceptedCacheDuration = TimeSpan.FromMinutes(5);
    private const string AcceptedCacheKey = "students:accepted";

    public async Task SaveAsync(StudentForm form, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        db.Students.Add(new Student
        {
            FullName = form.FullName,
            Tribe = form.Tribe,
            Country = form.Country,
            SubjectsStudied = form.SubjectsStudied,
            Period = form.Period,
            Contact = form.Contact,
            Notes = form.Notes,
            Status = ReviewStatus.Pending
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Student>> GetAcceptedAsync(CancellationToken ct = default)
    {
        if (cache.TryGetValue(AcceptedCacheKey, out IReadOnlyList<Student>? cached) && cached is not null)
            return cached;

        await using var db = await factory.CreateDbContextAsync(ct);
        var list = await db.Students
            .AsNoTracking()
            .Where(s => s.Status == ReviewStatus.Accepted)
            .OrderBy(s => s.FullName)
            .ToListAsync(ct);

        cache.Set(AcceptedCacheKey, list, AcceptedCacheDuration);
        return list;
    }

    public async Task<IReadOnlyList<Student>> GetPendingAsync(CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        return await db.Students
            .AsNoTracking()
            .Where(s => s.Status == ReviewStatus.Pending)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task SetStatusAsync(int id, ReviewStatus status, string? note, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var student = await db.Students.FindAsync(id, ct);
        if (student is not null)
        {
            student.Status = status;
            student.ReviewNote = note;
            await db.SaveChangesAsync(ct);
        }

        if (status is ReviewStatus.Accepted or ReviewStatus.Rejected)
            cache.Remove(AcceptedCacheKey);
    }
}
