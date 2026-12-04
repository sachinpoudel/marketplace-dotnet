using System;
using System.Text.Json;
using MarketPlace.Infrastructure.Persistence.Outbox.Converters;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MarketPlace.Infrastructure.Persistence.Outbox;

public class OutboxProcessor(
    ApplicationDbContext context,
    IOutboxEventTypeRegistry eventTypeRegistry,
    IPublisher publisher,
    ILogger<OutboxProcessor> logger
)
{
private static readonly JsonSerializerOptions SerializerOptions = new()
{
    Converters =
    {
        new VendorIdJsonConverter(),
        new OrderIdJsonConverter(),
        new ProductIdJsonConverter(),
        new PaymentIdJsonConverter()
    }
};
    public async Task ProcessPendingMessageAsync(CancellationToken cancellationToken = default)
    {
        var messages = await context
            .Set<OutboxMessage>()
            .Where(m => m.ProcessedOnUtc == null)
            .OrderBy(m => m.OccuredOnUtc)
            .Take(20)
            .ToListAsync(cancellationToken);

        foreach (var message in messages)
        {
            try
            {
                if (!eventTypeRegistry.TryGetType(message.Type, out var eventType))
                {
                    throw new InvalidOperationException(
                        $"Event type '{message.Type}' is not registered in the event type registry."
                    );
                }

                var domainEvent =
                    JsonSerializer.Deserialize(message.Content, eventType,SerializerOptions) as INotification
                    ?? throw new InvalidOperationException(
                        $"Failed to deserialize event of type '{message.Type}'."
                    );

                await publisher.Publish(domainEvent, cancellationToken);
                message.MarkAsProcessed();
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (System.Exception ex)
            {
                message.MarkAsFailed(ex.Message.Length > 4000 ? ex.Message[..4000] : ex.Message);
                logger.LogError(
                    ex,
                    "Error processing outbox message with ID {MessageId} and Type {MessageType}.",
                    message.Id,
                    message.Type
                );
                message.MarkAsFailed(ex.Message);
            }
        }
        await context.SaveChangesAsync(cancellationToken);
    }
}
