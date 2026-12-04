using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using MaketPlace.Application.Common.Interfaces.UnitOfWork;
using MarketPlace.Application.Common.Interfaces.Repositories;
using MarketPlace.Domain.Common.Entities;
using MarketPlace.Infrastructure.Persistence.Outbox;
using MediatR;
using Microsoft.EntityFrameworkCore.Storage;

namespace MarketPlace.Infrastructure.Persistence.UnitOfWork;

using System.Text.Json.Serialization;
using MarketPlace.Infrastructure.Persistence.Outbox.Converters;

public class UnitOfWork : IUnitOfWork, IDisposable
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction _currentTransaction; // this means that we can have only one transaction at a time
    private bool _disposed;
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

    public IProductRepository ProductRepository { get; }
    public ICategoryRepository CategoryRepository { get; }
    public IVendorRepository VendorRepository { get; }
    public IOrderRepository OrderRepository { get; }
    public ICartRepository CartRepository { get; }
    public IPaymentRepository PaymentRepository { get; }
    public IReviewRepository ReviewRepository { get; }

    public UnitOfWork(
        ApplicationDbContext context,
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IVendorRepository vendorRepository,
        IOrderRepository orderRepository,
        ICartRepository cartRepository,
        IPaymentRepository paymentRepository,
        IReviewRepository reviewRepository
    )
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        ProductRepository = productRepository;
        CategoryRepository = categoryRepository;
        VendorRepository = vendorRepository;
        OrderRepository = orderRepository;
        CartRepository = cartRepository;
        PaymentRepository = paymentRepository;
        ReviewRepository = reviewRepository;
    }

    public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var aggregatesWithEvents = _context
                .ChangeTracker.Entries<IAggregateRoot>()
                .Select(e => e.Entity)
                .Where(e => e.DomainEvents.Any())
                .ToList();

            var domainEvents = aggregatesWithEvents.SelectMany(e => e.DomainEvents).ToList();

            var outboxMessages = domainEvents
                .Select(domainEvent =>
                {
                    var eventType = domainEvent.GetType();

                    var type =
                        eventType.FullName
                        ?? throw new InvalidOperationException(
                            "Domain event type could not be determined."
                        );

                    var content = JsonSerializer.Serialize(
                        domainEvent,
                        eventType,
                        SerializerOptions
                    );
                    return new OutboxMessage(type, content);
                })
                .ToList();

            await _context.Set<OutboxMessage>().AddRangeAsync(outboxMessages, cancellationToken);

            foreach (var aggregate in aggregatesWithEvents)
                aggregate.ClearDomainEvents();

            var result = await _context.SaveChangesAsync(cancellationToken);

            if (_currentTransaction != null)
                await _currentTransaction.CommitAsync(cancellationToken);

            return result;
        }
        catch
        {
            if (_currentTransaction != null)
                await RollbackAsync(cancellationToken);

            throw;
        }
        finally
        {
            await DisposeTransactionAsync();
        }
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is null)
            return;

        try
        {
            await _currentTransaction.RollbackAsync(CancellationToken.None);
        }
        finally
        {
            await DisposeTransactionAsync();
        }
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default) // this method will be called before any operation that requires a transaction, like creating an order and payment
    {
        if (_currentTransaction is not null)
            throw new InvalidOperationException("A transaction is already in progress.");
        _currentTransaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    private async Task DisposeTransactionAsync()
    {
        if (_currentTransaction != null)
        {
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _currentTransaction?.Dispose();
        _currentTransaction = null;
        _disposed = true;
    }
}
