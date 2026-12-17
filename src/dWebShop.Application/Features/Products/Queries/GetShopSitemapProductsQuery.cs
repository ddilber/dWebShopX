using dWebShop.Application.Common.Interfaces;
using dWebShop.Domain.Entities.Products;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace dWebShop.Application.Features.Products.Queries;

public record ShopSitemapProduct(string Slug, int? BrandId, int[] CategoryIds);

public record GetShopSitemapProductsQuery : IRequest<List<ShopSitemapProduct>>;

public sealed class GetShopSitemapProductsQueryHandler(IAppDbContextFactory dbFactory)
    : IRequestHandler<GetShopSitemapProductsQuery, List<ShopSitemapProduct>>
{
    public async Task<List<ShopSitemapProduct>> Handle(GetShopSitemapProductsQuery request, CancellationToken ct)
    {
        await using var db = await dbFactory.CreateDbContextAsync(ct);
        return await db.Products.AsNoTracking()
            .Where(product => product.Status == ProductStatus.Active)
            .OrderBy(product => product.Slug)
            .Select(product => new ShopSitemapProduct(
                product.Slug, product.BrandId, product.Categories!.Select(category => category.Id).ToArray()))
            .ToListAsync(ct);
    }
}
