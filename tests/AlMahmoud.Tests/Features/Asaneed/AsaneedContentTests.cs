using AlMahmoud.Web.Features.Asaneed;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;

namespace AlMahmoud.Tests.Features.Asaneed;

public class AsaneedContentTests
{
    [Fact]
    public void RenderChains_ReturnsNonEmptyHtml()
    {
        var sut = NewContent(out var tmp);
        try
        {
            var html = sut.RenderChains();
            Assert.False(string.IsNullOrWhiteSpace(html));
            Assert.Contains("<", html);
        }
        finally { Cleanup(tmp); }
    }

    [Fact]
    public void RenderBooks_ReturnsNonEmptyHtml()
    {
        var sut = NewContent(out var tmp);
        try
        {
            var html = sut.RenderBooks();
            Assert.False(string.IsNullOrWhiteSpace(html));
            Assert.Contains("<", html);
        }
        finally { Cleanup(tmp); }
    }

    [Fact]
    public void RenderedHtml_DoesNotContainRawScriptTags()
    {
        var sut = NewContent(out var tmp);
        try
        {
            var chains = sut.RenderChains();
            var books = sut.RenderBooks();
            Assert.DoesNotContain("<script", chains, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("<script", books, StringComparison.OrdinalIgnoreCase);
        }
        finally { Cleanup(tmp); }
    }

    private static AsaneedContent NewContent(out string webRoot)
    {
        webRoot = Path.Combine(Path.GetTempPath(), $"AsaneedTests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(Path.Combine(webRoot, "files"));
        File.WriteAllText(Path.Combine(webRoot, "files", "asaneed_chains.md"), "# الأسانيد\n\nسلسلة **الإسناد**.");
        File.WriteAllText(Path.Combine(webRoot, "files", "asaneed_books.md"), "# الكتب\n\nقائمة الكتب.");

        return new AsaneedContent(new FakeEnv(webRoot));
    }

    private static void Cleanup(string webRoot)
    {
        try { Directory.Delete(webRoot, recursive: true); } catch { /* best effort */ }
    }

    private sealed class FakeEnv(string webRoot) : IWebHostEnvironment
    {
        public string WebRootPath { get; set; } = webRoot;
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string EnvironmentName { get; set; } = "Test";
        public string ApplicationName { get; set; } = "AlMahmoud.Tests";
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}