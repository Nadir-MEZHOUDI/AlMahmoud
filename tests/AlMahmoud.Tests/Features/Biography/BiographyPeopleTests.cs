using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using AlMahmoud.Web.Features.Biography;

namespace AlMahmoud.Tests.Features.Biography;

public class BiographyPeopleTests
{
    [Fact]
    public void EveryPerson_AppearsInTheBiographyText()
    {
        var text = SectionsText();
        var names = BiographyPeople.Teachers.Concat(BiographyPeople.StudentGroups.SelectMany(g => g.People)).Select(p => p.Name);
        Assert.All(names, n => Assert.Contains(n, text));
    }

    [Fact]
    public void FiveTeachers_GrantedIjaza()
        => Assert.Equal(5, BiographyPeople.Teachers.Count(t => t.GrantedIjaza));

    [Fact]
    public void StudentGroups_PointAtExistingChapters()
        => Assert.All(BiographyPeople.StudentGroups, g => Assert.Contains(BiographyToc.Items, i => i.Id == g.SectionId));

    [Fact]
    public void ChapterTitles_MatchTheirContent()
    {
        Assert.Contains("مؤلفاته", BiographyToc.Items[8].Title);
        Assert.Contains("أراجيزه", BiographyToc.Items[9].Title);
    }

    private static string SectionsText([CallerFilePath] string here = "")
    {
        var dir = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(here)!, "../../../../src/AlMahmoud.Web/Features/Biography/Sections"));
        var raw = string.Concat(Directory.GetFiles(dir, "*.razor").Select(File.ReadAllText));
        return Regex.Replace(raw, "<[^>]+>", "");
    }
}
