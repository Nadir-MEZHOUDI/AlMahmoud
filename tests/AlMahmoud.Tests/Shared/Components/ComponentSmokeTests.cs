using AlMahmoud.Data;
using AlMahmoud.Web.Features.Biography;
using AlMahmoud.Web.Features.Ijazat;
using AlMahmoud.Web.Shared.Components;
using Bunit;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AlMahmoud.Tests.Shared.Components;

public class PageHeroTests : TestContext
{
    [Fact]
    public void Renders_Title_And_Subtitle()
    {
        var cut = RenderComponent<PageHero>(parameters => parameters
            .Add(p => p.Title, "الترجمة")
            .Add(p => p.Subtitle, "السيرة العلمية"));

        Assert.Contains("الترجمة", cut.Markup);
        Assert.Contains("السيرة العلمية", cut.Markup);
        Assert.Contains("page-hero", cut.Markup);
    }
}

public class SectionCardTests : TestContext
{
    [Fact]
    public void Wraps_ChildContent_In_Card_Class()
    {
        var cut = RenderComponent<SectionCard>(parameters => parameters
            .AddChildContent("<p>محتوى تجريبي</p>"));

        Assert.Contains("card", cut.Markup);
        Assert.Contains("محتوى تجريبي", cut.Markup);
    }
}

public class BiographySectionTests : TestContext
{
    [Fact]
    public void Renders_Meta_And_ChildContent_With_Section_Id()
    {
        var cut = RenderComponent<BiographySection>(parameters => parameters
            .Add(p => p.Meta, BiographyToc.Items[0])
            .AddChildContent("<p class=\"para\">فقرة اختبارية</p>"));

        Assert.Contains("id=\"sec1\"", cut.Markup);
        Assert.Contains("section-card", cut.Markup);
        Assert.Contains("01", cut.Markup);
        Assert.Contains(BiographyToc.Items[0].Title, cut.Markup);
        Assert.Contains("فقرة اختبارية", cut.Markup);
    }

    [Fact]
    public void Error_Report_Link_Present()
    {
        var cut = RenderComponent<BiographySection>(parameters => parameters
            .Add(p => p.Meta, BiographyToc.Items[0])
            .AddChildContent("x"));

        Assert.Contains("أبلغ عن خطأ", cut.Markup);
        Assert.Contains("/feedback/error", cut.Markup);
        Assert.Contains("ref=", cut.Markup);
    }
}

public class IjazatPageSmokeTests : TestContext
{
    public IjazatPageSmokeTests()
    {
        Services.AddSingleton<IConfiguration>(new ConfigurationBuilder().Build());
        Services.AddSingleton<IHttpContextAccessor>(new HttpContextAccessor());
    }

    [Fact]
    public void IjazatPage_RendersAllGalleryCards()
    {
        var cut = RenderComponent<Ijazat>();

        Assert.Contains("page-hero", cut.Markup);
        Assert.Contains("نماذج الإجازات", cut.Markup);
        Assert.Contains("وليست من إجازات الشيخ المحمود", cut.Markup);

        foreach (var sample in IjazaSamples.All)
        {
            Assert.Contains(sample.Title, cut.Markup);
            Assert.Contains(sample.Path, cut.Markup);
        }

        var anchors = cut.FindAll("a.btn-primary");
        Assert.Equal(IjazaSamples.All.Count, anchors.Count);
    }
}

public class SeoSchemaTests
{
    [Fact]
    public void Combine_ProducesValidJson()
    {
        var json = AlMahmoud.Web.Shared.SeoSchema.Combine(
            AlMahmoud.Web.Shared.SeoSchema.WebPage("https://x.test", "s", "n", "d", "/p"),
            AlMahmoud.Web.Shared.SeoSchema.Breadcrumb("https://x.test", ("a", "/")));

        using var doc = System.Text.Json.JsonDocument.Parse(json);
        Assert.Equal(2, doc.RootElement.GetArrayLength());
    }
}
