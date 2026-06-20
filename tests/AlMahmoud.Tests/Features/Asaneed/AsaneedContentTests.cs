using AlMahmoud.Web.Features.Asaneed;

namespace AlMahmoud.Tests.Features.Asaneed;

public class AsaneedContentTests
{
    [Fact]
    public void RenderChains_ReturnsNonEmptyHtml()
    {
        var html = AsaneedContent.RenderChains();

        Assert.False(string.IsNullOrWhiteSpace(html));
        Assert.Contains("<", html);
    }

    [Fact]
    public void RenderBooks_ReturnsNonEmptyHtml()
    {
        var html = AsaneedContent.RenderBooks();

        Assert.False(string.IsNullOrWhiteSpace(html));
        Assert.Contains("<", html);
    }

    [Fact]
    public void RenderedHtml_DoesNotContainRawScriptTags()
    {
        var chains = AsaneedContent.RenderChains();
        var books = AsaneedContent.RenderBooks();

        Assert.DoesNotContain("<script", chains, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<script", books, StringComparison.OrdinalIgnoreCase);
    }
}