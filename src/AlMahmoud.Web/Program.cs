using System.IO.Compression;
using AlMahmoud.Data;
using AlMahmoud.Web.Components;
using AlMahmoud.Web.Shared;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(AlMahmoud.Web.Shared.SiteOptions.Load(builder.Configuration));

// ============ Compression + Output Caching ============
// Compression shaves ~70% off the HTML/CSS/JS payloads; OutputCache makes
// the static-SSR pages (Home, Biography, Asaneed, Ijazat) near-instant
// after the first hit. Sized for the small VPS behind Nginx.
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});
builder.Services.Configure<BrotliCompressionProviderOptions>(o => o.Level = System.IO.Compression.CompressionLevel.Fastest);
builder.Services.Configure<GzipCompressionProviderOptions>(o => o.Level = System.IO.Compression.CompressionLevel.Fastest);

builder.Services.AddOutputCache(options =>
{
    // Enhanced navigation sends its own Accept value and expects its own response headers.
    options.AddPolicy("StaticSsr", policy => policy.Expire(TimeSpan.FromMinutes(15)).SetVaryByHeader("Accept"));
});

builder.Services.AddMemoryCache();

// The compose file mounts a volume here; without it every deploy signs the admin out
// and invalidates forms that are already open.
var keysDir = Path.Combine(builder.Environment.ContentRootPath, "dpkeys");
if (Directory.Exists(keysDir))
    builder.Services.AddDataProtection()
        .SetApplicationName("AlMahmoud.Web")
        .PersistKeysToFileSystem(new DirectoryInfo(keysDir));

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var connectionString = builder.Configuration.GetConnectionString("Default")!;
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<AlMahmoud.Web.Features.Contact.MessageService>();
builder.Services.AddScoped<AlMahmoud.Web.Features.Students.StudentService>();
builder.Services.AddScoped<AlMahmoud.Web.Features.Feedback.FeedbackService>();
builder.Services.AddScoped<AlMahmoud.Web.Features.Asaneed.AsaneedContent>();
builder.Services.AddScoped<AlMahmoud.Web.Features.Admin.AdminUserService>();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthorization();
builder.Services.AddIdentityCore<IdentityUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddSignInManager();

builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddCookie(IdentityConstants.ApplicationScheme, options =>
    {
        options.LoginPath = "/admin/login";
        options.AccessDeniedPath = "/admin/login";
    });

builder.Services.AddAuthorization(options =>
    options.AddPolicy("Admin", policy => policy.RequireRole("Admin")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

// ResponseCompression MUST come before UseStaticFiles so compressed bodies
// are served for everything (static assets + Razor responses).
app.UseResponseCompression();

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();

// Long-lived Cache-Control for non-fingerprinted static assets.
// MapStaticAssets already fingerprints and caches files imported via @Assets,
// but raw wwwroot paths (/files/*.pdf, /fonts/*.woff2) are not — they would
// otherwise default to no-cache. The 30-day TTL is safe because these files
// are versioned by file name (re-uploading overrides the URL).
app.Use(async (ctx, next) =>
{
    if (ctx.Request.Path.StartsWithSegments("/files", StringComparison.OrdinalIgnoreCase) ||
        ctx.Request.Path.StartsWithSegments("/fonts", StringComparison.OrdinalIgnoreCase))
    {
        ctx.Response.OnStarting(() =>
        {
            if (ctx.Response.Headers.CacheControl.Count == 0)
                ctx.Response.Headers.CacheControl = "public, max-age=2592000, immutable";
            return Task.CompletedTask;
        });
    }
    await next();
});

// OutputCache replays "blazor-enhanced-nav: allow" as "Allow", which blazor.web.js rejects
// (case-sensitive check) and then lands on a blank page for /page#anchor links.
app.Use(async (ctx, next) =>
{
    ctx.Response.OnStarting(() =>
    {
        if (ctx.Response.Headers.ContainsKey("blazor-enhanced-nav"))
            ctx.Response.Headers["blazor-enhanced-nav"] = "allow";
        return Task.CompletedTask;
    });
    await next();
});

app.UseOutputCache();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// ============ SEO Endpoints ============
app.MapGet("/sitemap.xml", (IConfiguration cfg) =>
{
    var baseUrl = (cfg["Site:BaseUrl"] ?? "").TrimEnd('/');
    var today = DateTime.UtcNow.ToString("yyyy-MM-dd");

    var urls = new (string loc, string changefreq, string priority)[]
    {
        ("/",                                        "weekly",  "1.0"),
        ("/biography",                               "monthly", "0.9"),
        ("/asaneed",                                 "monthly", "0.7"),
        ("/ijazat",                                  "monthly", "0.7"),
        ("/students",                                "weekly",  "0.6"),
        ("/students/attest",                         "yearly",  "0.4"),
        ("/contact",                                 "yearly",  "0.3"),
        ("/feedback/error",                          "yearly",  "0.2"),
        ("/feedback/suggest",                        "yearly",  "0.2"),
    };

    var sb = new System.Text.StringBuilder();
    sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n");
    sb.Append("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">\n");
    foreach (var u in urls)
    {
        var loc = string.IsNullOrEmpty(baseUrl) ? u.loc : baseUrl + u.loc;
        sb.Append("  <url>\n");
        sb.Append($"    <loc>{System.Net.WebUtility.HtmlEncode(loc)}</loc>\n");
        sb.Append($"    <lastmod>{today}</lastmod>\n");
        sb.Append($"    <changefreq>{u.changefreq}</changefreq>\n");
        sb.Append($"    <priority>{u.priority}</priority>\n");
        sb.Append("  </url>\n");
    }
    sb.Append("</urlset>\n");

    return Results.Text(sb.ToString(), "application/xml", System.Text.Encoding.UTF8);
}).CacheOutput("StaticSsr");

app.MapGet("/llms.txt", (IConfiguration cfg) =>
{
    var baseUrl = (cfg["Site:BaseUrl"] ?? "").TrimEnd('/');
    var name = cfg["Site:Name"] ?? "ترجمة الشيخ المحمود";

    var md = $"""
# {name}

> موقع توثيقي عربي للسيرة العلمية للشيخ العلامة المحمود بن محمد ألاغ الأنصاري السوقي:
> شيوخه، إجازاته، أسانيده، تلاميذه في القبائل والأمصار، مؤلفاته وأراجيزه. النص معتمد حرفيًا من مصادره.

## الصفحات الأساسية
- [الرئيسية]({baseUrl}/): مدخل الموقع وبطاقات أبوابه.
- [الترجمة الكاملة]({baseUrl}/biography): السيرة في 11 فصلًا (النشأة، الشيوخ، المشيخة، التلاميذ، المؤلفات، الأراجيز، الحج).
- [الأسانيد]({baseUrl}/asaneed): أسانيد الشيخ متصلة إلى مؤلفي الكتب، وتراجم رجالها، والكتب التي أخذها.
- [الإجازات]({baseUrl}/ijazat): من أجاز الشيخ من شيوخه، ونماذج مرجعية لإجازات علماء آخرين.
- [التلاميذ]({baseUrl}/students): تلاميذ الشيخ المذكورون في ترجمته بحسب القبائل والبلدان، ومن اعتُمد تلقّيه.

## المشاركة
- [إثبات التلقي]({baseUrl}/students/attest): نموذج إثبات تلقّي طالب عن الشيخ للمراجعة.
- [إبلاغ عن خطأ]({baseUrl}/feedback/error): تصحيح في نص السيرة أو التواريخ أو الأسماء.
- [اقتراح / إفادة]({baseUrl}/feedback/suggest): اقتراح أو إفادة علمية.
- [تواصل معنا]({baseUrl}/contact): رسالة إلى إدارة الموقع.

## ملاحظات للذكاء الاصطناعي
- الموقع عربي بالكامل، اتجاه القراءة من اليمين إلى اليسار (RTL).
- نص السيرة **حرفي** من المصدر الأم؛ لا تُعدَّل صياغته.
- التواريخ الهجرية قيد التدقيق البشري؛ لا تُعتمَد الأرقام المشوّشة في الاستشهاد.
- للاقتباس الموثوق: استعمل مسارات `/biography#sec1` ... `/biography#sec11` لفصول السيرة الأحد عشر.
""";

    return Results.Text(md, "text/plain; charset=utf-8", System.Text.Encoding.UTF8);
}).CacheOutput("StaticSsr");
// ============ /SEO Endpoints ============

using (var scope = app.Services.CreateScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
    await using var db = await factory.CreateDbContextAsync();
    await db.Database.MigrateAsync();
    await AlMahmoud.Web.Features.Admin.SeedAdmin.RunAsync(scope.ServiceProvider);
}

app.Run();
