namespace dWebShop.Web.Services;

public sealed class SiteUrl(IConfiguration configuration)
{
    public string Canonical(string path) =>
        (configuration["SiteUrl"] ?? Seo.BaseUrl).TrimEnd('/') + "/" + path.TrimStart('/');
}
