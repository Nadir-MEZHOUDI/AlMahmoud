using Markdig;
using Microsoft.AspNetCore.Hosting;

namespace AlMahmoud.Web.Features.Asaneed;

public class AsaneedContent(IWebHostEnvironment env)
{
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder().UsePipeTables().Build();

    private string ChainsPath => Path.Combine(env.WebRootPath, "files", "asaneed_chains.md");
    private string BooksPath => Path.Combine(env.WebRootPath, "files", "asaneed_books.md");

    public string RenderChains() => Markdown.ToHtml(File.ReadAllText(ChainsPath), Pipeline);

    public string RenderBooks() => Markdown.ToHtml(File.ReadAllText(BooksPath), Pipeline);
}
