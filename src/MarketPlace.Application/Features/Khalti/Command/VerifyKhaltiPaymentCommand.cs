using MarketPlace.Application.Features.Khalti.Dto;
using MarketPlace.Domain.Common.ResultPattern;
using MediatR;

namespace MarketPlace.Application.Features.Khalti.Command;

public sealed record VerifyKhaltiPaymentCommand(string Pidx, Guid? OrderId = null)
    : IRequest<Result<VerifyKhaltiPaymentDto>>;
