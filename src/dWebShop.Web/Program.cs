using System.Text;
using System.Xml;
using dWebShop.Application;
using dWebShop.Application.Features.Blog.Queries;
using dWebShop.Application.Features.Brands.Queries;
using dWebShop.Application.Features.Inspirations.Queries;
using dWebShop.Application.Features.Products.Queries;
using dWebShop.Domain.Entities.Users;
using dWebShop.Infrastructure;
using dWebShop.Infrastructure.Persistence;
using dWebShop.Web;
using dWebShop.Web.Components;
using dWebShop.Web.Components.Pages.Public;
using dWebShop.Web.Services;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .AddJsonFile("appsettings.json", optional: false)
        .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", optional: true)
        .AddEnvironmentVariables()
        .Build())
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/dwebshop-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 14)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();
builder.WebHost.UseStaticWebAssets();

// Add services to the container.
builder.Services.AddMemoryCache();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddScoped<CurrentUser>();
builder.Services.AddScoped<ShopCatalogService>();
builder.Services.AddScoped<PageStatus>();
builder.Services.AddSingleton<SiteUrl>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login";
    options.AccessDeniedPath = "/access-denied";
    options.Cookie.HttpOnly = true;
    options.SlidingExpiration = true;
});

builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

// Initialize database and seed data
using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<AppDbContextInitializer>();
    await initializer.MigrateAsync();
    await initializer.SeedAsync();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseStatusCodePagesWithReExecute("/not-found");
PageStatus.UseForRequests(app);
app.UseContentSecurityPolicy();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

var sharedUploads = app.Configuration["SharedUploadsPath"];
if (!string.IsNullOrWhiteSpace(sharedUploads))
{
    var absPath = Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, sharedUploads));
    Directory.CreateDirectory(absPath);
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(absPath),
        RequestPath = ""
    });
}

app.MapStaticAssets();
app.MapOgImage();
app.MapRazorComponents<App>()
    // frame-ancestors is part of our own CSP (SecurityHeaders.cs); stop Blazor
    // from sending a second, frame-ancestors-only CSP header.
    .AddInteractiveServerRenderMode(o => o.ContentSecurityFrameAncestorsPolicy = null);

foreach (var brand in BrandDetail.TechnicalGuideSlugs)
{
    app.MapMethods($"/{brand}", [HttpMethods.Get, HttpMethods.Head], (HttpRequest request) =>
        Results.Redirect($"/brands/{brand}/vodic{request.QueryString}", permanent: true));
}

// Category slugs from the old import (temeljni-premazi0123...) were renamed to
// parent-prefixed ones; keep the old shop URLs working with a 301.
foreach (var (oldSlug, newSlug) in dWebShop.Domain.Constants.LegacyCategorySlugs.OldToNew)
{
    app.MapMethods($"/shop/{{brand}}/{oldSlug}", [HttpMethods.Get, HttpMethods.Head], (string brand, HttpRequest request) =>
        Results.Redirect($"/shop/{Uri.EscapeDataString(brand)}/{newSlug}{request.QueryString}", permanent: true));
}

// Logout endpoint — GET so Blazor interactive components can navigate to it directly
app.MapGet("/logout", async (SignInManager<ApplicationUser> signInManager) =>
{
    await signInManager.SignOutAsync();
    return Results.Redirect("/login");
});

app.MapGet("/sitemap.xml", async (IMediator mediator, ShopCatalogService catalog, SiteUrl siteUrl, CancellationToken ct) =>
{
    var paths = new HashSet<string>(StringComparer.Ordinal)
    {
        "/", "/about", "/services", "/projects", "/brands", "/contact",
        "/shop", "/aktualnosti", "/privacy", "/terms"
    };

    try
    {
        var brands = await mediator.Send(new GetBrandsQuery(), ct);
        foreach (var brand in brands)
        {
            paths.Add($"/shop/{brand.Slug}");
        }

        var products = await mediator.Send(new GetShopSitemapProductsQuery(), ct);
        foreach (var product in products)
            paths.Add($"/shop/p/{product.Slug}");

        var categoriesByBrand = await catalog.GetCategoriesByBrandAsync(ct);
        var occupiedCategories = products.ToLookup(product => product.BrandId);
        foreach (var brand in brands)
        {
            if (!categoriesByBrand.TryGetValue(brand.Slug, out var roots))
                continue;

            var categoryIds = occupiedCategories[brand.Id].SelectMany(product => product.CategoryIds).ToHashSet();
            AddCategoryPaths(roots, brand.Slug, categoryIds);
        }
    }
    catch (Exception ex) when (!ct.IsCancellationRequested)
    {
        app.Logger.LogWarning(ex, "Sitemap catalogue entries are incomplete");
    }

    foreach (var brand in BrandDetail.PublicSlugs)
    {
        paths.Add($"/brands/{brand}");
        paths.Add($"/brands/{brand}/inspiracija");
    }
    foreach (var brand in BrandDetail.TechnicalGuideSlugs)
        paths.Add($"/brands/{brand}/vodic");

    try
    {
        var articles = await mediator.Send(new GetInspirationsQuery(Published: true), ct);
        foreach (var a in articles)
            paths.Add($"/brands/{a.BrandSlug}/inspiracija/{a.Slug}");
    }
    catch (Exception ex) when (!ct.IsCancellationRequested)
    {
        app.Logger.LogWarning(ex, "Sitemap inspiration entries are unavailable");
    }

    try
    {
        // Aktualnosti — the public blog list is curated by this tag, so the
        // sitemap follows the same filter the page does.
        var news = await mediator.Send(new GetPublishedPostsQuery(
            Page: 1,
            PageSize: int.MaxValue,
            TagSlug: "aktualnosti"), ct);
        foreach (var post in news.Items)
            paths.Add($"/aktualnosti/{post.Slug}");
    }
    catch (Exception ex) when (!ct.IsCancellationRequested)
    {
        app.Logger.LogWarning(ex, "Sitemap news entries are unavailable");
    }

    using var ms = new MemoryStream();
    // A StringBuilder-backed XmlWriter stamps encoding="utf-16" in the prolog
    // (because .NET strings are UTF-16). Served as UTF-8 that mismatch makes
    // parsers reject the file — Google Search Console: "Unsupported file
    // format". Write UTF-8 bytes (no BOM) so the declaration matches the body.
    var xmlSettings = new XmlWriterSettings
    {
        Indent = true,
        Async = false,
        Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
    };
    using (var writer = XmlWriter.Create(ms, xmlSettings))
    {
        writer.WriteStartDocument();
        writer.WriteStartElement("urlset", "http://www.sitemaps.org/schemas/sitemap/0.9");
        foreach (var path in paths.Order(StringComparer.Ordinal))
        {
            writer.WriteStartElement("url");
            writer.WriteElementString("loc", siteUrl.Canonical(path));
            writer.WriteEndElement();
        }
        writer.WriteEndElement();
        writer.WriteEndDocument();
    }

    return Results.Bytes(ms.ToArray(), "application/xml");

    bool AddCategoryPaths(IEnumerable<ShopCategoryVm> categories, string brandSlug, HashSet<int> occupiedIds)
    {
        var hasProducts = false;
        foreach (var category in categories)
        {
            var hasDescendantProducts = AddCategoryPaths(category.Children, brandSlug, occupiedIds);
            if (hasDescendantProducts || occupiedIds.Contains(category.Id))
            {
                paths.Add($"/shop/{brandSlug}/{category.Slug}");
                hasProducts = true;
            }
        }
        return hasProducts;
    }
});

app.Run();
