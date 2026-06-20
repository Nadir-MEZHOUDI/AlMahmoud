using AlMahmoud.Data.Entities;
using AlMahmoud.Tests.Helpers;
using AlMahmoud.Web.Features.Students;
using Microsoft.EntityFrameworkCore;

namespace AlMahmoud.Tests.Features.Students;

public class StudentServiceTests
{
    [Fact]
    public async Task SaveAsync_PersistsAsPendingAndCopiesAllFields()
    {
        var dbName = TestDbContextFactory.NewDbName();
        var sut = new StudentService(TestDbContextFactory.Create(dbName));

        await sut.SaveAsync(new StudentForm
        {
            FullName = "أحمد بن محمد",
            Tribe = "تنسلمت",
            Country = "موريتانيا",
            SubjectsStudied = "القرآن والقراءات",
            Period = "1990–1995",
            Contact = "+222…",
            Notes = "ملاحظة"
        });

        await using var verify = TestDbContextFactory.NewContext(dbName);
        var saved = Assert.Single(verify.Students.ToList());
        Assert.Equal("أحمد بن محمد", saved.FullName);
        Assert.Equal("تنسلمت", saved.Tribe);
        Assert.Equal("موريتانيا", saved.Country);
        Assert.Equal("القرآن والقراءات", saved.SubjectsStudied);
        Assert.Equal("1990–1995", saved.Period);
        Assert.Equal("+222…", saved.Contact);
        Assert.Equal("ملاحظة", saved.Notes);
        Assert.Equal(ReviewStatus.Pending, saved.Status);
        Assert.Null(saved.ReviewNote);
    }

    [Fact]
    public async Task GetAcceptedAsync_ReturnsOnlyAcceptedOrderedByFullName()
    {
        var dbName = TestDbContextFactory.NewDbName();
        await using (var seed = TestDbContextFactory.NewContext(dbName))
        {
            seed.Students.Add(new Student { FullName = "بكر", Status = ReviewStatus.Pending });
            seed.Students.Add(new Student { FullName = "أحمد", Status = ReviewStatus.Accepted });
            seed.Students.Add(new Student { FullName = "زيد", Status = ReviewStatus.Accepted });
            seed.Students.Add(new Student { FullName = "خالد", Status = ReviewStatus.Rejected });
            await seed.SaveChangesAsync();
        }

        var sut = new StudentService(TestDbContextFactory.Create(dbName));
        var accepted = await sut.GetAcceptedAsync();

        Assert.Equal(2, accepted.Count);
        Assert.Equal(new[] { "أحمد", "زيد" }, accepted.Select(s => s.FullName));
    }

    [Fact]
    public async Task GetPendingAsync_ReturnsOnlyPendingOrderedByCreatedDesc()
    {
        var dbName = TestDbContextFactory.NewDbName();
        await using (var seed = TestDbContextFactory.NewContext(dbName))
        {
            seed.Students.Add(new Student { FullName = "First",  Status = ReviewStatus.Pending, CreatedAt = DateTimeOffset.UtcNow.AddMinutes(-30) });
            seed.Students.Add(new Student { FullName = "Last",   Status = ReviewStatus.Pending, CreatedAt = DateTimeOffset.UtcNow.AddMinutes(-1)  });
            seed.Students.Add(new Student { FullName = "Accepted", Status = ReviewStatus.Accepted });
            await seed.SaveChangesAsync();
        }

        var sut = new StudentService(TestDbContextFactory.Create(dbName));
        var pending = await sut.GetPendingAsync();

        Assert.Equal(2, pending.Count);
        Assert.Equal(new[] { "Last", "First" }, pending.Select(s => s.FullName));
    }

    [Fact]
    public async Task SetStatusAsync_UpdatesStatusAndReviewNote()
    {
        var dbName = TestDbContextFactory.NewDbName();
        int id;
        await using (var seed = TestDbContextFactory.NewContext(dbName))
        {
            var s = new Student { FullName = "X", Status = ReviewStatus.Pending };
            seed.Students.Add(s);
            await seed.SaveChangesAsync();
            id = s.Id;
        }

        var sut = new StudentService(TestDbContextFactory.Create(dbName));
        await sut.SetStatusAsync(id, ReviewStatus.Accepted, "موافقة الشيخ");

        await using var verify = TestDbContextFactory.NewContext(dbName);
        var s2 = await verify.Students.FindAsync(id);
        Assert.NotNull(s2);
        Assert.Equal(ReviewStatus.Accepted, s2!.Status);
        Assert.Equal("موافقة الشيخ", s2.ReviewNote);
    }

    [Fact]
    public async Task SetStatusAsync_OnMissingId_DoesNotThrow()
    {
        var sut = new StudentService(TestDbContextFactory.Create(TestDbContextFactory.NewDbName()));

        await sut.SetStatusAsync(999_999, ReviewStatus.Rejected, "ن");
    }
}