using AlMahmoud.Data;
using AlMahmoud.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlMahmoud.Web.Features.Feedback;

public class FeedbackService(IDbContextFactory<AppDbContext> factory)
{
    public async Task SaveAsync(FeedbackForm form, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        db.Feedbacks.Add(new Data.Entities.Feedback
        {
            Type = form.Type,
            Name = form.Name,
            Contact = form.Contact,
            SectionRef = form.SectionRef,
            Quote = form.Quote,
            Content = form.Content,
            Status = ReviewStatus.Pending
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Data.Entities.Feedback>> GetByTypeAsync(FeedbackType? type = null, ReviewStatus? status = null, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var query = db.Feedbacks.AsQueryable();
        if (type.HasValue)
            query = query.Where(f => f.Type == type.Value);
        if (status.HasValue)
            query = query.Where(f => f.Status == status.Value);
        return await query
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task SetStatusAsync(int id, ReviewStatus status, string? adminNotes, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var feedback = await db.Feedbacks.FindAsync(new object[] { id }, ct);
        if (feedback is not null)
        {
            feedback.Status = status;
            feedback.AdminNotes = adminNotes;
            await db.SaveChangesAsync(ct);
        }
    }
}
