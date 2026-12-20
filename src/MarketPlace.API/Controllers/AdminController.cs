using MarketPlace.Application.Features.Admin.Vendors.Command.ApproveVendors;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MarketPlace.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController(IMediator mediator) : ControllerBase
    {
        [HttpPost("approve-vendor/{vendorId:guid}")]
        public async Task<IActionResult> ApproveVendor(
            [FromRoute] Guid vendorId
        )
        {
            var result = await mediator.Send(new ApproveVendorCommand(vendorId));
            return  result.IsFailure ? Problem(result.Error.Message) : Ok(result);
        }
    }
}
