using System.Net;
using System.Text.Json;

namespace AlMahmoud.Web.Shared;

/// <summary>
/// يولّد JSON-LD من بيانات الموقع (مصدر واحد للحقيقة) لتفادي JSON يدوي هشّ.
/// كل المخرجات عربية RTL، متوافقة مع Schema.org، صالحة لـ Google Rich Results
/// وقابلة للاقتباس من زواحف الـ LLM (GPTBot/ClaudeBot/PerplexityBot/Google-Extended).
/// </summary>
public static class SeoSchema
{
    private static readonly JsonSerializerOptions Json = new()
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = false,
    };

    public static string Website(string baseUrl, string siteName, string description, string locale)
    {
        var node = new Dictionary<string, object?>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "WebSite",
            ["@id"] = baseUrl + "/#website",
            ["url"] = baseUrl + "/",
            ["name"] = siteName,
            ["inLanguage"] = "ar",
            ["description"] = description,
            ["publisher"] = new Dictionary<string, object?>
            {
                ["@type"] = "Organization",
                ["@id"] = baseUrl + "/#org",
                ["name"] = siteName,
                ["url"] = baseUrl + "/",
            },
        };
        return Serialize(node);
    }

    public static string Person(string baseUrl, string a3lamBaseUrl, string a3lamId, string description)
    {
        var sameAs = new List<object>();
        if (!string.IsNullOrEmpty(a3lamBaseUrl) && !string.IsNullOrEmpty(a3lamId))
            sameAs.Add($"{a3lamBaseUrl.TrimEnd('/')}/scholars/{WebUtility.UrlEncode(a3lamId)}");

        var node = new Dictionary<string, object?>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "Person",
            ["@id"] = baseUrl + "/biography#person",
            ["name"] = "المحمود بن محمد ألاغ الأنصاري",
            ["honorificPrefix"] = "الشيخ العلامة",
            ["alternateName"] = "الشيخ المحمود الأنصاري",
            ["description"] = description,
            ["jobTitle"] = "عالم، مسنِد",
            ["knowsAbout"] = new[]
            {
                "النحو",
                "البلاغة",
                "المنطق",
                "أصول الفقه",
                "الفقه المالكي",
                "الإسناد",
            },
            ["nationality"] = "أنصاري سوقي",
            ["url"] = baseUrl + "/biography",
            ["sameAs"] = sameAs,
        };
        return Serialize(node);
    }

    public static string BiographyArticle(string baseUrl, string siteName, string description, string personId)
    {
        var node = new Dictionary<string, object?>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "Article",
            ["@id"] = baseUrl + "/biography#article",
            ["headline"] = "ترجمة الشيخ العلامة المحمود بن محمد ألاغ الأنصاري",
            ["description"] = description,
            ["inLanguage"] = "ar",
            ["url"] = baseUrl + "/biography",
            ["author"] = new Dictionary<string, object?>
            {
                ["@type"] = "Organization",
                ["@id"] = baseUrl + "/#org",
                ["name"] = siteName,
            },
            ["publisher"] = new Dictionary<string, object?>
            {
                ["@type"] = "Organization",
                ["@id"] = baseUrl + "/#org",
                ["name"] = siteName,
                ["url"] = baseUrl + "/",
            },
            ["about"] = new Dictionary<string, object?>
            {
                ["@id"] = personId,
            },
            ["isPartOf"] = new Dictionary<string, object?>
            {
                ["@id"] = baseUrl + "/#website",
            },
        };
        return Serialize(node);
    }

    public static string Breadcrumb(string baseUrl, params (string Name, string Path)[] items)
    {
        var list = new List<object>();
        for (var i = 0; i < items.Length; i++)
        {
            var (name, path) = items[i];
            var url = path.StartsWith("http") ? path : baseUrl + (path.StartsWith("/") ? path : "/" + path);
            list.Add(new Dictionary<string, object?>
            {
                ["@type"] = "ListItem",
                ["position"] = i + 1,
                ["name"] = name,
                ["item"] = url,
            });
        }

        var node = new Dictionary<string, object?>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "BreadcrumbList",
            ["itemListElement"] = list,
        };
        return Serialize(node);
    }

    public static string WebPage(string baseUrl, string siteName, string name, string description, string path)
    {
        var node = new Dictionary<string, object?>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "WebPage",
            ["@id"] = baseUrl + path + "#webpage",
            ["url"] = baseUrl + path,
            ["name"] = name,
            ["description"] = description,
            ["inLanguage"] = "ar",
            ["isPartOf"] = new Dictionary<string, object?> { ["@id"] = baseUrl + "/#website" },
            ["publisher"] = new Dictionary<string, object?> { ["@id"] = baseUrl + "/#org" },
        };
        return Serialize(node);
    }

    public static string Collection(string baseUrl, string name, string description, IEnumerable<(string Name, string Url, string Size, string Format)> items)
    {
        var hasPart = items.Select(x => new Dictionary<string, object?>
        {
            ["@type"] = "CreativeWork",
            ["name"] = x.Name,
            ["url"] = x.Url.StartsWith("http") ? x.Url : baseUrl + x.Url,
            ["encodingFormat"] = x.Format,
            ["contentSize"] = x.Size,
        }).ToList();

        var node = new Dictionary<string, object?>
        {
            ["@context"] = "https://schema.org",
            ["@type"] = "Collection",
            ["@id"] = baseUrl + "/ijazat#collection",
            ["name"] = name,
            ["description"] = description,
            ["inLanguage"] = "ar",
            ["hasPart"] = hasPart,
        };
        return Serialize(node);
    }

    public static string Combine(params string[] scripts)
    {
        return "[" + string.Join(",", scripts.Where(s => !string.IsNullOrEmpty(s))) + "]";
    }

    private static string Serialize(object node)
    {
        var json = JsonSerializer.Serialize(node, Json);
        return json.Replace("<", "\\u003c", StringComparison.Ordinal)
                   .Replace(">", "\\u003e", StringComparison.Ordinal)
                   .Replace("&", "\\u0026", StringComparison.Ordinal);
    }
}
