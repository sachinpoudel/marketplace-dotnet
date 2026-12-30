using MarketPlace.API.Handlers;
using MarketPlace.Application.Features.Reviews.Command.Create;
using MarketPlace.Application.Features.Reviews.Query.GetReviewById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MarketPlace.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(
            [FromBody] CreateReviewcommand request,
            CancellationToken cancellationToken
        )
        {
            var result = await mediator.Send(request, cancellationToken);
            return result.IsFailure ? result.Error!.ToActionResult(HttpContext) : Ok(result.Value);
        }

        [HttpGet("{reviewId:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetReview(
            [FromRoute] Guid reviewId,
            CancellationToken cancellationToken
        )
        {
            var query = new GetReviewByIdQuery(reviewId);
            var result = await mediator.Send(query, cancellationToken);
            return result.IsFailure ? result.Error!.ToActionResult(HttpContext) : Ok(result.Value);
        }
    }
}
