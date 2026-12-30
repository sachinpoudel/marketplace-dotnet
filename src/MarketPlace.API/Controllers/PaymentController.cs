using MarketPlace.API.Handlers;
using MarketPlace.Application.Features.Khalti.Command;
using MarketPlace.Application.Features.Payments.Command.Create;
using MarketPlace.Application.Features.Payments.Command.Pay;
using MarketPlace.Application.Features.Payments.Command.Refund;
using MarketPlace.Domain.Common.BaseErrors;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketPlace.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PaymentController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        CreatePaymentCommand request,
        CancellationToken cancellationToken
    )
    {
        var result = await mediator.Send(request, cancellationToken);
        return result.IsFailure ? result.Error!.ToActionResult(HttpContext) : Ok(result.Value);
    }

    [HttpPost("pay")]
    public async Task<IActionResult> Pay(
        PayPaymentCommand request,
        CancellationToken cancellationToken
    )
    {
        var result = await mediator.Send(request, cancellationToken);
        return result.IsFailure ? result.Error!.ToActionResult(HttpContext) : Ok(result.Value);
    }

    [HttpGet("khalti-callback")]
    [AllowAnonymous]
    public async Task<IActionResult> KhaltiCallback(
        [FromQuery] string pidx,
        [FromQuery(Name = "purchase_order_id")] Guid orderId,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(pidx))
        {
            return BaseError
                .BadRequest("Missing pidx parameter.", "The 'pidx' query parameter is required.")
                .ToActionResult(HttpContext);
        }

        var result = await mediator.Send(
            new VerifyKhaltiPaymentCommand(pidx, orderId),
            cancellationToken
        );

        return result.IsFailure
            ? result.Error!.ToActionResult(HttpContext)
            : Ok(new { Message = "Payment verified and completed.", Data = result.Value });
    }

    [HttpPost("refund")]
    public async Task<IActionResult> Refund(
        RefundPaymentCommand request,
        CancellationToken cancellationToken
    )
    {
        var result = await mediator.Send(request, cancellationToken);
        return result.IsFailure ? result.Error!.ToActionResult(HttpContext) : Ok(result.Value);
    }
}
