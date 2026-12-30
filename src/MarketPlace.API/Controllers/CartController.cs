using MarketPlace.API.Handlers;
using MarketPlace.Application.Features.Carts.Commands.AddItem;
using MarketPlace.Application.Features.Carts.Commands.ChangeQuantity;
using MarketPlace.Application.Features.Carts.Commands.RemoveItem;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketPlace.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        AddCartItemCommand command,
        CancellationToken cancellationToken
    )
    {
        var result = await mediator.Send(command, cancellationToken);
        return result.IsFailure ? result.Error!.ToActionResult(HttpContext) : Ok(result.Value);
    }

    [HttpPut("change-quantity/{cartId:guid}/items/{productId:guid}")]
    public async Task<IActionResult> ChangeQuantity(
        [FromRoute] Guid cartId,
        [FromRoute] Guid productId,
        [FromBody] ChangeQuantityCommand request,
        CancellationToken cancellationToken
    )
    {
        var command = new ChangeQuantityCommand(
            cartId,
            productId,
            request.Quantity
        );

        var result = await mediator.Send(command, cancellationToken);
        return result.IsFailure ? result.Error!.ToActionResult(HttpContext) : Ok(result.Value);
    }

    [HttpDelete("items/{cartItemId:guid}")]
    public async Task<IActionResult> RemoveItem(
        [FromRoute] Guid cartItemId,
        CancellationToken cancellationToken
    )
    {
        var command = new RemoveItemCommand(cartItemId);
        var result = await mediator.Send(command, cancellationToken);
        return result.IsFailure ? result.Error!.ToActionResult(HttpContext) : Ok(result.Value);
    }
}
