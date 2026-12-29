using MarketPlace.Application.Common.Interfaces.Repositories;
using MarketPlace.Application.Features.Products.Command.Create;
using MarketPlace.Application.Features.Products.Dtos;
using MarketPlace.Application.Features.Products.Queries.GetProductById;
using MarketPlace.Application.Features.Products.Queries.GetProductsList;
using MarketPlace.Domain.Common.ResultPattern;
using MarketPlace.Domain.Products.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketPlace.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = "VendorOnly")]
    public async Task<IActionResult> CreateProduct(
        CreateProductCommand request,
        CancellationToken cancellationToken
    )
    {
        var result = await mediator.Send(request, cancellationToken);
        return result.IsFailure ? Problem(result.Error.Message) : Ok(result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllProducts(
        [FromQuery] GetProductsListQuery query,
        CancellationToken cancellationToken
    )
    {
        var result = await mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{productId:guid}")]
    public async Task<IActionResult> GetProductDetail(
        [FromRoute] Guid productId,
        CancellationToken cancellationToken
    )
    {
        var query = new GetProductDetailQuery(productId);
        var result = await mediator.Send(query, cancellationToken);

        return result.IsFailure ? Problem(result.Error.Message) : Ok(result.Value);
    }
}
