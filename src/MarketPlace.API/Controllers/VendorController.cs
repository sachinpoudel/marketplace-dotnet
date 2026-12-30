using MarketPlace.API.Contracts.Vendors;
using MarketPlace.API.Handlers;
using MarketPlace.Application.Features.Vendors.Command;
using MarketPlace.Application.Features.Vendors.Command.Create;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketPlace.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VendorController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [Consumes("multipart/form-data")]
    [Authorize]
    public async Task<IActionResult> CreateVendor(
        [FromForm] CreateVendorRequest request,
        CancellationToken cancellationToken
    )
    {
        var images = request.ProfileUrl?.Select(file => new ImageUploadCommand(
            file.OpenReadStream(),
            file.FileName
        ));
        var command = new CreateVendorCommand(
            request.LegalName,
            request.TradeName,
            request.Description,
            images?.ToList(),
            request.BusinessAddress,
            request.ContactEmail
        );
        var result = await mediator.Send(command, cancellationToken);
        return result.IsFailure ? result.Error!.ToActionResult(HttpContext) : Ok(result.Value);
    }
}
