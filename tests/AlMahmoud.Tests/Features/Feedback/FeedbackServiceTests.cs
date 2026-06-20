using AlMahmoud.Data.Entities;
using AlMahmoud.Tests.Helpers;
using AlMahmoud.Web.Features.Feedback;
using Microsoft.EntityFrameworkCore;

namespace AlMahmoud.Tests.Features.Feedback;

public class FeedbackServiceTests
{
    [Fact]
    public async Task SaveAsync_PersistsAsPendingAndCopiesAllFields()
    {
        var dbName = TestDbContextFactory.NewDbName();
        var sut = new FeedbackService(TestDbContextFactory.Create(dbName));

        await sut.SaveAsync(new FeedbackForm
        {
            Type = FeedbackType.ErrorReport,
            Name = "مراجع",
            Contact = "reviewer@example.com",
            SectionRef = "الفصل 3 — تلامذته القريبون",
            Quote = "نص قديم",
            Content = "الصحيح: نص جديد"
        });

        await using var verify = TestDbContextFactory.NewContext(dbName);
        var saved = Assert.Single(verify.Feedbacks.ToList());
        Assert.Equal(FeedbackType.ErrorReport, saved.Type);
        Assert.Equal("مراجع", saved.Name);
        Assert.Equal("reviewer@example.com", saved.Contact);
        Assert.Equal("الفصل 3 — تلامذته القريبون", saved.SectionRef);
        Assert.Equal("نص قديم", saved.Quote);
        Assert.Equal("الصحيح: نص جديد", saved.Content);
        Assert.Equal(ReviewStatus.Pending, saved.Status);
    }

    [Fact]
    public async Task GetByTypeAsync_NoFilters_ReturnsAllOrderedByCreatedDesc()
    {
        var dbName = TestDbContextFactory.NewDbName();
        await using (var seed = TestDbContextFactory.NewContext(dbName))
        {
            seed.Feedbacks.Add(new Data.Entities.Feedback { Type = FeedbackType.ErrorReport, Content = "e", CreatedAt = DateTimeOffset.UtcNow.AddMinutes(-2) });
            seed.Feedbacks.Add(new Data.Entities.Feedback { Type = FeedbackType.Suggestion,  Content = "s", CreatedAt = DateTimeOffset.UtcNow.AddMinutes(-1) });
            seed.Feedbacks.Add(new Data.Entities.Feedback { Type = FeedbackType.Ifada,      Content = "i", CreatedAt = DateTimeOffset.UtcNow });
            await seed.SaveChangesAsync();
        }

        var sut = new FeedbackService(TestDbContextFactory.Create(dbName));
        var all = await sut.GetByTypeAsync();

        Assert.Equal(3, all.Count);
        Assert.Equal(new[] { "i", "s", "e" }, all.Select(f => f.Content));
    }

    [Fact]
    public async Task GetByTypeAsync_FiltersByTypeAndStatus()
    {
        var dbName = TestDbContextFactory.NewDbName();
        await using (var seed = TestDbContextFactory.NewContext(dbName))
        {
            seed.Feedbacks.Add(new Data.Entities.Feedback { Type = FeedbackType.ErrorReport, Content = "e1", Status = ReviewStatus.Pending });
            seed.Feedbacks.Add(new Data.Entities.Feedback { Type = FeedbackType.ErrorReport, Content = "e2", Status = ReviewStatus.Accepted });
            seed.Feedbacks.Add(new Data.Entities.Feedback { Type = FeedbackType.Suggestion,  Content = "s1", Status = ReviewStatus.Pending });
            await seed.SaveChangesAsync();
        }

        var sut = new FeedbackService(TestDbContextFactory.Create(dbName));

        var onlyErrors = await sut.GetByTypeAsync(type: FeedbackType.ErrorReport);
        Assert.Equal(2, onlyErrors.Count);
        Assert.All(onlyErrors, f => Assert.Equal(FeedbackType.ErrorReport, f.Type));

        var pendingErrors = await sut.GetByTypeAsync(type: FeedbackType.ErrorReport, status: ReviewStatus.Pending);
        Assert.Single(pendingErrors);
        Assert.Equal("e1", pendingErrors[0].Content);
    }

    [Fact]
    public async Task SetStatusAsync_UpdatesStatusAndAdminNotes()
    {
        var dbName = TestDbContextFactory.NewDbName();
        int id;
        await using (var seed = TestDbContextFactory.NewContext(dbName))
        {
            var f = new Data.Entities.Feedback { Type = FeedbackType.Suggestion, Content = "x" };
            seed.Feedbacks.Add(f);
            await seed.SaveChangesAsync();
            id = f.Id;
        }

        var sut = new FeedbackService(TestDbContextFactory.Create(dbName));
        await sut.SetStatusAsync(id, ReviewStatus.Rejected, "غير ملائم");

        await using var verify = TestDbContextFactory.NewContext(dbName);
        var f2 = await verify.Feedbacks.FindAsync(id);
        Assert.NotNull(f2);
        Assert.Equal(ReviewStatus.Rejected, f2!.Status);
        Assert.Equal("غير ملائم", f2.AdminNotes);
    }

    [Fact]
    public async Task SetStatusAsync_OnMissingId_DoesNotThrow()
    {
        var sut = new FeedbackService(TestDbContextFactory.Create(TestDbContextFactory.NewDbName()));

        await sut.SetStatusAsync(999_999, ReviewStatus.Accepted, null);
    }
}