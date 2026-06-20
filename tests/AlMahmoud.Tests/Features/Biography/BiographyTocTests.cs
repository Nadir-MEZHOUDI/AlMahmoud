using AlMahmoud.Web.Features.Biography;

namespace AlMahmoud.Tests.Features.Biography;

public class BiographyTocTests
{
    [Fact]
    public void HasExactlyElevenItems()
    {
        Assert.Equal(11, BiographyToc.Items.Count);
    }

    [Fact]
    public void NumbersRunSequentiallyFromOneToEleven()
    {
        var numbers = BiographyToc.Items.Select(i => i.Number).ToArray();
        Assert.Equal(Enumerable.Range(1, 11), numbers);
    }

    [Fact]
    public void IdsAreUniqueAndFormattedAsExpected()
    {
        var ids = BiographyToc.Items.Select(i => i.Id).ToArray();
        Assert.Equal(ids.Length, ids.Distinct().Count());
        Assert.All(ids, id => Assert.StartsWith("sec", id));
        for (var i = 0; i < ids.Length; i++)
            Assert.Equal($"sec{i + 1}", ids[i]);
    }

    [Fact]
    public void TitlesAreNonEmptyArabicStrings()
    {
        Assert.All(BiographyToc.Items, item =>
        {
            Assert.False(string.IsNullOrWhiteSpace(item.Title));
            Assert.Contains(item.Title, c => c >= 0x0600 && c <= 0x06FF);
        });
    }

    [Fact]
    public void IndexerByNumber_ReturnsExpectedSection()
    {
        var section3 = BiographyToc.Items.First(x => x.Number == 3);
        Assert.Equal("sec3", section3.Id);
        Assert.Contains("تلامذته", section3.Title);
    }
}