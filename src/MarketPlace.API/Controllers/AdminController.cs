using MarketPlace.API.Handlers;
using MarketPlace.Application.Features.Admin.Vendors.Command.ApproveVendors;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketPlace.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "AdminOnly")]
    public class AdminController(IMediator mediator) : ControllerBase
    {
        [HttpPost("approve-vendor/{vendorId:guid}")]
        public async Task<IActionResult> ApproveVendor(
            [FromRoute] Guid vendorId,
            CancellationToken cancellationToken
        )
        {
            var result = await mediator.Send(new ApproveVendorCommand(vendorId), cancellationToken);
            return result.IsFailure ? result.Error!.ToActionResult(HttpContext) : Ok(result.Value);
        }
    }
}
