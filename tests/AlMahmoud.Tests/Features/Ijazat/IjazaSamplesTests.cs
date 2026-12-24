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
            Assert.DoesNotContain(":\\", s.Path);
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

    [Fact]
    public void All_Paths_PointAtExistingFiles()
    {
        var root = WebRoot();
        Assert.All(IjazaSamples.All, s => Assert.True(File.Exists(Path.Combine(root, s.Path.TrimStart('/'))), s.Path));
    }

    private static string WebRoot([System.Runtime.CompilerServices.CallerFilePath] string here = "")
        => Path.GetFullPath(Path.Combine(Path.GetDirectoryName(here)!, "../../../../src/AlMahmoud.Web/wwwroot"));
}
