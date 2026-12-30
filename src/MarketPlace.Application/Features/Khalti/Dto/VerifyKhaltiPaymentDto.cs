namespace MarketPlace.Application.Features.Khalti.Dto;

public sealed record VerifyKhaltiPaymentDto(
    Guid OrderId,
    string Pidx,
    string Status,
    string? TransactionId,
    string? Message
);
