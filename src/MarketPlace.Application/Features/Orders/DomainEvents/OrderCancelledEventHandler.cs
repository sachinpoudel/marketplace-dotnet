
using System;
using MaketPlace.Application.Common.Interfaces.UnitOfWork;
using MarketPlace.Application.Common.Interfaces.Repositories;
using MarketPlace.Application.Features.Payments.Command.Refund;
using MarketPlace.Domain.Common.BaseErrors.Errors;
using MarketPlace.Domain.Orders.Enums;
using MarketPlace.Domain.Orders.Events;
using MarketPlace.Domain.Payments.Enums;
using MediatR;

namespace MarketPlace.Application.Features.Orders.DomainEvents;

public sealed class OrderCancelledEventHandler(
    IOrderRepository orderRepository,
    IProductRepository productRepository,
    IPaymentRepository paymentRepository
) : INotificationHandler<OrderCancelledEvent>
{
    public async Task Handle(
        OrderCancelledEvent notification,
        CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetOrderByIdAsync(
            notification.OrderId,
            cancellationToken
        );

        if (order is null)
            throw new InvalidOperationException(
                "Order not found for this event."
            );

        var payment = await paymentRepository.GetPaymentByOrderIdAsync(
            order.Id,
            cancellationToken
        );

        switch (order.ReservationStatus)
        {
            case OrderReservationStatus.Active:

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

                    product.ReleaseReservedStock(item.Quantity);
                }

                var releaseResult = order.ReleaseReservation();

                if (releaseResult.IsFailure)
                    throw new InvalidOperationException(
                        "Failed to release order reservation."
                    );

                break;

            case OrderReservationStatus.Consumed:

                foreach(var item in order.Items)
                {
                    var result = order.RestoreStock();
                    if(result.IsFailure)
                        throw new InvalidOperationException(
                            "Failed to restore stock for the order."
                        );
                    var product = await productRepository.GetByIdAsync(
                        item.ProductId,
                        cancellationToken
                    );
                    if(product is null)
                        throw new InvalidOperationException(
                            $"Product {item.ProductId} not found."
                        );
                    product.ReStock(item.Quantity);
                }
                break;

            case OrderReservationStatus.Released:
                break;

            default:
                throw new InvalidOperationException(
                    "Unknown reservation status."
                );
        }

        if (payment is not null)
        {
            switch (payment.Status)
            {
                case PaymentStatus.Pending:
                    payment.MarkAsFailed();
                    break;

                case PaymentStatus.Completed:
                    payment.MarkAsRefundPending();
                    break;

                case PaymentStatus.RefundPending:
                case PaymentStatus.Refunded:
                    break;

                default:
                    throw new InvalidOperationException(
                        "Unsupported payment status."
                    );
            }
        }

    }
}
