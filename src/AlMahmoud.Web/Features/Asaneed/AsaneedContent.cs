using Markdig;

namespace AlMahmoud.Web.Features.Asaneed;

public static class AsaneedContent
{
    private static readonly string ChainsPath = Path.Combine("wwwroot", "files", "asaneed_chains.md");
    private static readonly string BooksPath = Path.Combine("wwwroot", "files", "asaneed_books.md");

    public static string RenderChains() => Markdown.ToHtml(File.ReadAllText(ChainsPath));

    public static string RenderBooks() => Markdown.ToHtml(File.ReadAllText(BooksPath));
}
