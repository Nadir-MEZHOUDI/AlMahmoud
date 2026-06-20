using AlMahmoud.Data;
using AlMahmoud.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlMahmoud.Web.Features.Contact;

public class MessageService(IDbContextFactory<AppDbContext> factory)
{
    public async Task SaveAsync(ContactForm form, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        db.Messages.Add(new Message
        {
            Name = form.Name,
            Email = form.Email,
            Subject = form.Subject,
            Body = form.Body
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Message>> GetUnreadAsync(CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        return await db.Messages
            .AsNoTracking()
            .Where(m => !m.IsRead)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Message>> GetAllAsync(CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        return await db.Messages
            .AsNoTracking()
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task MarkReadAsync(int id, bool isRead, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var message = await db.Messages.FindAsync(id, ct);
        if (message is not null)
        {
            message.IsRead = isRead;
            await db.SaveChangesAsync(ct);
        }
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var message = await db.Messages.FindAsync(id, ct);
        if (message is not null)
        {
            db.Messages.Remove(message);
            await db.SaveChangesAsync(ct);
        }
    }
}
