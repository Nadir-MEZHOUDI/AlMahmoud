using AlMahmoud.Web.Features.Ijazat;

namespace AlMahmoud.Tests.Features.Ijazat;

public class IjazaSamplesTests
{
    [Fact]
    public void All_HasAtLeastOneSample()
    {
        Assert.NotEmpty(IjazaSamples.All);
    }

    [Fact]
    public void All_Paths_AreRelativeAndPointAtFilesFolder()
    {
        Assert.All(IjazaSamples.All, s =>
        {
            Assert.StartsWith("/files/", s.Path);
            Assert.DoesNotContain("..", s.Path);
            Assert.False(Path.IsPathRooted(s.Path));
        });
    }

    [Fact]
    public void All_Titles_AreNonEmpty()
    {
        Assert.All(IjazaSamples.All, s => Assert.False(string.IsNullOrWhiteSpace(s.Title)));
    }

    [Fact]
    public void All_PathsAreUnique()
    {
        var paths = IjazaSamples.All.Select(s => s.Path).ToList();
        Assert.Equal(paths.Count, paths.Distinct().Count());
    }

    [Fact]
    public void All_SizeLabels_AreNonEmpty()
    {
        Assert.All(IjazaSamples.All, s => Assert.False(string.IsNullOrWhiteSpace(s.SizeLabel)));
    }
}