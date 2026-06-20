using AlMahmoud.Data.Entities;
using AlMahmoud.Tests.Helpers;
using AlMahmoud.Web.Features.Contact;
using Microsoft.EntityFrameworkCore;

namespace AlMahmoud.Tests.Features.Contact;

public class MessageServiceTests
{
    [Fact]
    public async Task SaveAsync_PersistsMessageWithFormFields()
    {
        var dbName = TestDbContextFactory.NewDbName();
        var factory = TestDbContextFactory.Create(dbName);
        var sut = new MessageService(factory);

        await sut.SaveAsync(new ContactForm
        {
            Name = "فاطمة",
            Email = "fatima@example.com",
            Subject = "استفسار",
            Body = "السلام عليكم"
        });

        await using var verify = TestDbContextFactory.NewContext(dbName);
        var all = await verify.Messages.ToListAsync();
        var saved = Assert.Single(all);
        Assert.Equal("فاطمة", saved.Name);
        Assert.Equal("fatima@example.com", saved.Email);
        Assert.Equal("استفسار", saved.Subject);
        Assert.Equal("السلام عليكم", saved.Body);
        Assert.False(saved.IsRead);
        Assert.True(saved.CreatedAt <= DateTimeOffset.UtcNow);
    }

    [Fact]
    public async Task SaveAsync_AllowsNullEmailAndSubject()
    {
        var dbName = TestDbContextFactory.NewDbName();
        var factory = TestDbContextFactory.Create(dbName);
        var sut = new MessageService(factory);

        await sut.SaveAsync(new ContactForm
        {
            Name = "زائر",
            Email = null,
            Subject = null,
            Body = "بدون تفاصيل"
        });

        await using var verify = TestDbContextFactory.NewContext(dbName);
        var saved = Assert.Single(verify.Messages.ToList());
        Assert.Null(saved.Email);
        Assert.Null(saved.Subject);
    }

    [Fact]
    public async Task GetUnreadAsync_ReturnsOnlyUnreadOrderedByCreatedDesc()
    {
        var dbName = TestDbContextFactory.NewDbName();
        await using (var seed = TestDbContextFactory.NewContext(dbName))
        {
            seed.Messages.Add(new Message { Name = "A", Body = "x", CreatedAt = DateTimeOffset.UtcNow.AddMinutes(-30), IsRead = true });
            seed.Messages.Add(new Message { Name = "B", Body = "y", CreatedAt = DateTimeOffset.UtcNow.AddMinutes(-10), IsRead = false });
            seed.Messages.Add(new Message { Name = "C", Body = "z", CreatedAt = DateTimeOffset.UtcNow.AddMinutes(-20), IsRead = false });
            await seed.SaveChangesAsync();
        }

        var sut = new MessageService(TestDbContextFactory.Create(dbName));
        var unread = await sut.GetUnreadAsync();

        Assert.Equal(2, unread.Count);
        Assert.Equal(new[] { "B", "C" }, unread.Select(m => m.Name));
        Assert.All(unread, m => Assert.False(m.IsRead));
    }

    [Fact]
    public async Task GetAllAsync_OrdersByCreatedDescending()
    {
        var dbName = TestDbContextFactory.NewDbName();
        await using (var seed = TestDbContextFactory.NewContext(dbName))
        {
            seed.Messages.Add(new Message { Name = "Old", Body = "o", CreatedAt = DateTimeOffset.UtcNow.AddDays(-2) });
            seed.Messages.Add(new Message { Name = "New", Body = "n", CreatedAt = DateTimeOffset.UtcNow.AddDays(-1) });
            await seed.SaveChangesAsync();
        }

        var sut = new MessageService(TestDbContextFactory.Create(dbName));
        var all = await sut.GetAllAsync();

        Assert.Equal(new[] { "New", "Old" }, all.Select(m => m.Name));
    }

    [Fact]
    public async Task MarkReadAsync_TogglesReadFlag()
    {
        var dbName = TestDbContextFactory.NewDbName();
        int id;
        await using (var seed = TestDbContextFactory.NewContext(dbName))
        {
            var m = new Message { Name = "X", Body = "x" };
            seed.Messages.Add(m);
            await seed.SaveChangesAsync();
            id = m.Id;
        }

        var sut = new MessageService(TestDbContextFactory.Create(dbName));
        await sut.MarkReadAsync(id, isRead: true);
        await using var verify = TestDbContextFactory.NewContext(dbName);
        Assert.True((await verify.Messages.FindAsync(id))!.IsRead);

        await sut.MarkReadAsync(id, isRead: false);
        await using var verify2 = TestDbContextFactory.NewContext(dbName);
        Assert.False((await verify2.Messages.FindAsync(id))!.IsRead);
    }

    [Fact]
    public async Task MarkReadAsync_OnMissingId_DoesNotThrow()
    {
        var dbName = TestDbContextFactory.NewDbName();
        var sut = new MessageService(TestDbContextFactory.Create(dbName));

        await sut.MarkReadAsync(999_999, isRead: true);

        await using var verify = TestDbContextFactory.NewContext(dbName);
        Assert.Empty(verify.Messages);
    }

    [Fact]
    public async Task DeleteAsync_RemovesRow()
    {
        var dbName = TestDbContextFactory.NewDbName();
        int id;
        await using (var seed = TestDbContextFactory.NewContext(dbName))
        {
            var m = new Message { Name = "Doomed", Body = "x" };
            seed.Messages.Add(m);
            await seed.SaveChangesAsync();
            id = m.Id;
        }

        var sut = new MessageService(TestDbContextFactory.Create(dbName));
        await sut.DeleteAsync(id);

        await using var verify = TestDbContextFactory.NewContext(dbName);
        Assert.Null(await verify.Messages.FindAsync(id));
    }

    [Fact]
    public async Task DeleteAsync_OnMissingId_DoesNotThrow()
    {
        var sut = new MessageService(TestDbContextFactory.Create(TestDbContextFactory.NewDbName()));

        await sut.DeleteAsync(999_999);
    }
}