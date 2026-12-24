using AlMahmoud.Data;
using AlMahmoud.Data.Entities;
using AlMahmoud.Tests.Helpers;
using AlMahmoud.Web.Features.Feedback;
using AlMahmoud.Web.Features.Students;
using Bunit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using FeedbackPage = AlMahmoud.Web.Features.Admin.Feedback;
using StudentsPage = AlMahmoud.Web.Features.Admin.Students;

namespace AlMahmoud.Tests.Features.Admin;

/// <summary>The review pages used to throw as soon as one item was pending.</summary>
public class AdminReviewPagesTests : TestContext
{
    private readonly string _dbName = TestDbContextFactory.NewDbName();

    public AdminReviewPagesTests()
    {
        Services.AddMemoryCache();
        Services.AddSingleton<IDbContextFactory<AppDbContext>>(TestDbContextFactory.Create(_dbName));
        Services.AddScoped<StudentService>();
        Services.AddScoped<FeedbackService>();
    }

    [Fact]
    public void Students_AcceptsPendingRequestWithNote()
    {
        using (var seed = TestDbContextFactory.NewContext(_dbName))
        {
            seed.Students.Add(new Student { FullName = "سامي", Status = ReviewStatus.Pending });
            seed.SaveChanges();
        }

        var cut = RenderComponent<StudentsPage>();
        cut.Find("textarea").Change("موافقة");
        cut.Find("button.btn-primary").Click();

        using var verify = TestDbContextFactory.NewContext(_dbName);
        var saved = verify.Students.Single();
        Assert.Equal(ReviewStatus.Accepted, saved.Status);
        Assert.Equal("موافقة", saved.ReviewNote);
    }

    [Fact]
    public void Feedback_RejectsPendingItemWithNote()
    {
        using (var seed = TestDbContextFactory.NewContext(_dbName))
        {
            seed.Feedbacks.Add(new Data.Entities.Feedback { Content = "ملاحظة", Status = ReviewStatus.Pending });
            seed.SaveChanges();
        }

        var cut = RenderComponent<FeedbackPage>();
        cut.Find("textarea").Change("مكرر");
        cut.Find("button.btn-outline").Click();

        using var verify = TestDbContextFactory.NewContext(_dbName);
        var saved = verify.Feedbacks.Single();
        Assert.Equal(ReviewStatus.Rejected, saved.Status);
        Assert.Equal("مكرر", saved.AdminNotes);
    }
}
