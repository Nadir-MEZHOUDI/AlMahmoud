namespace AlMahmoud.Web.Shared;

public sealed class SiteOptions
{
    public string BaseUrl { get; set; } = "";
    public string Name { get; set; } = "";
    public string ShortName { get; set; } = "";
    public string Locale { get; set; } = "ar_AR";
    public string Description { get; set; } = "";
    public string DefaultOgImage { get; set; } = "/og-default.png";
    public string A3lamBaseUrl { get; set; } = "";
    public string A3lamScholarId { get; set; } = "";

    public static SiteOptions Load(IConfiguration cfg) => new()
    {
        BaseUrl = (cfg["Site:BaseUrl"] ?? "").TrimEnd('/'),
        Name = cfg["Site:Name"] ?? "ترجمة الشيخ المحمود",
        ShortName = cfg["Site:ShortName"] ?? "ترجمة الشيخ المحمود",
        Locale = cfg["Site:Locale"] ?? "ar_AR",
        Description = cfg["Site:Description"] ?? "",
        DefaultOgImage = cfg["Site:DefaultOgImage"] ?? "/og-default.png",
        A3lamBaseUrl = (cfg["A3lam:BaseUrl"] ?? "").TrimEnd('/'),
        A3lamScholarId = cfg["A3lam:ScholarId"] ?? "",
    };

    public string Url(string path)
    {
        if (string.IsNullOrEmpty(BaseUrl)) return path.StartsWith("/") ? path : "/" + path;
        return BaseUrl + (path.StartsWith("/") ? path : "/" + path);
    }

    public string AbsoluteImage(string? image = null)
    {
        var img = image ?? DefaultOgImage;
        if (img.StartsWith("http://") || img.StartsWith("https://")) return img;
        if (!img.StartsWith("/")) img = "/" + img;
        return Url(img);
    }
}
