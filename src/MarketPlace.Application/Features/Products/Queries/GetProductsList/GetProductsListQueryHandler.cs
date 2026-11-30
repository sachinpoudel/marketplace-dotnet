

using MarketPlace.Application.Common.Interfaces.Repositories;
using MarketPlace.Application.Common.Models;
using MarketPlace.Application.Features.Products.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace MarketPlace.Application.Features.Products.Queries.GetProductsList;

public class GetProductsListQueryHandler
    : IRequestHandler<GetProductsListQuery, PaginatedList<ProductsListItemDto>>
{
    private readonly IProductRepository _productRepository;

    public GetProductsListQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<PaginatedList<ProductsListItemDto>> Handle(
        GetProductsListQuery request,
        CancellationToken cancellationToken)
    {
        var query = _productRepository.Query().AsNoTracking();

        if (request.CategoryId is not null)
        {
            query = query.Where(p =>
                p.CategoryIds.Contains(request.CategoryId));
        }

        if (request.VendorId is not null)
        {
            query = query.Where(p =>
                p.VendorId == request.VendorId);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            query = query.Where(p =>
                p.Name.Contains(request.SearchTerm));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var products = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var items = products.Select(p => new ProductsListItemDto(
            p.Id.Value,
            p.Name,
            p.Price,
            p.Images.Select(x => x.Url).ToList(),
            p.Status.ToString(),
            p.Description,
            p.Tags.Select(x => x.Name).ToList(),
            p.Sku,
            p.StockQuantity
        )).ToList();

        return new PaginatedList<ProductsListItemDto>(
            items,
            totalCount,
            request.PageNumber,
            request.PageSize
        );
    }
}
