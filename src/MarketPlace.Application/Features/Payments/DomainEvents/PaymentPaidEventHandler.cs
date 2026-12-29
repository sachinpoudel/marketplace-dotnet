using System;
using MaketPlace.Application.Common.Interfaces.UnitOfWork;
using MarketPlace.Application.Common.Interfaces.Repositories;
using MarketPlace.Domain.Carts;
using MarketPlace.Domain.Orders.Enums;
using MarketPlace.Domain.Payments.Enums;
using MarketPlace.Domain.Payments.Events;
using MediatR;

namespace MarketPlace.Application.Features.Payments.DomainEvents;



public sealed class PaymentPaidEventHandler(
    IOrderRepository orderRepository,
    IProductRepository productRepository,
    ICartRepository cartRepository,
    IPaymentRepository paymentRepository,
    IUnitOfWork unitOfWork
) : INotificationHandler<PaymentPaidEvent>
{
    public async Task Handle(
        PaymentPaidEvent notification,
        CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetOrderByIdAsync(
            notification.OrderId,
            cancellationToken
        );

        if (order is null)
            throw new InvalidOperationException(
                "Order not found for this payment."
            );

        var payment = await paymentRepository.GetPaymentByOrderIdAsync(
            order.Id,
            cancellationToken
        );

        if (payment is null)
            throw new InvalidOperationException(
                "Payment not found for this order."
            );

        if (payment.Status != PaymentStatus.Completed)
            throw new InvalidOperationException(
                "Payment has not been completed."
            );

        if (order.ReservationStatus == OrderReservationStatus.Consumed &&
            order.Status == OrderStatus.Confirmed)
            return;

        if (order.Status != OrderStatus.Pending)
            throw new InvalidOperationException(
                "Only pending orders can be confirmed."
            );

        if (order.ReservationStatus != OrderReservationStatus.Active)
            throw new InvalidOperationException(
                "Order reservation is not active."
            );

        foreach (var item in order.Items)
        {
            var product = await productRepository.GetByIdAsync(
                item.ProductId,
                cancellationToken
            );

            if (product is null)
                throw new InvalidOperationException(
                    $"Product {item.ProductId} not found."
                );

            var result = product.CommitReservedStock(item.Quantity);

            if (result.IsFailure)
                throw new InvalidOperationException(
                    $"Failed to commit stock for product {item.ProductId}."
                );
        }

        var reservationResult = order.ConsumeReservation();

        if (reservationResult.IsFailure)
            throw new InvalidOperationException(
                "Failed to consume order reservation."
            );

        var confirmResult = order.Confirm();

        if (confirmResult.IsFailure)
            throw new InvalidOperationException(
                "Failed to confirm order."
            );

        var cart = await cartRepository.GetCartByUserIdAsync(
            order.UserId,
            cancellationToken
        );

        if (cart is not null)
        {
            var productIds = order.Items
                .Select(item => item.ProductId)
                .ToHashSet();

            var cartItemIds = cart.Items
                .Where(item => productIds.Contains(item.ProductId))
                .Select(item => item.Id)
                .ToList();

            if (cartItemIds.Count > 0)
                cart.RemoveItems(cartItemIds);
        }

        await unitOfWork.CommitAsync(cancellationToken);
    }
}
