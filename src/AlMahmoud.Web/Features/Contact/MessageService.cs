using AlMahmoud.Data;
using AlMahmoud.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AlMahmoud.Web.Features.Contact;

public class MessageService(IDbContextFactory<AppDbContext> factory)
{
    public async Task SaveAsync(ContactForm form, string? spamReason = null, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        db.Messages.Add(new Message
        {
            Name = form.Name,
            Email = form.Email,
            Subject = form.Subject,
            Body = form.Body,
            SpamReason = spamReason
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Message>> GetUnreadAsync(CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        return await db.Messages
            .AsNoTracking()
            .Where(m => !m.IsRead && m.SpamReason == null)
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

    /// <summary>Moves a message to the spam folder, or back to the inbox when the reason is null.</summary>
    public async Task SetSpamAsync(int id, string? reason, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var message = await db.Messages.FindAsync([id], ct);
        if (message is not null)
        {
            message.SpamReason = reason;
            await db.SaveChangesAsync(ct);
        }
    }

    public async Task DeleteManyAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        db.Messages.RemoveRange(await db.Messages.Where(m => ids.Contains(m.Id)).ToListAsync(ct));
        await db.SaveChangesAsync(ct);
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
