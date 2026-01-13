using BtgOrders.Application.Abstractions;
using BtgOrders.Application.Messages;
using BtgOrders.Domain.Entities;
using MassTransit;

namespace BtgOrders.Infrastructure.Messaging;

public sealed class OrderCreatedConsumer : IConsumer<OrderCreatedMessage>
{
    private readonly IOrdersRepository _repo;

    public OrderCreatedConsumer(IOrdersRepository repo) => _repo = repo;

    public async Task Consume(ConsumeContext<OrderCreatedMessage> context)
    {
        var msg = context.Message;

        if (string.IsNullOrWhiteSpace(msg.OrderId) || string.IsNullOrWhiteSpace(msg.CustomerId))
            return;

        var items = msg.Items ?? Enumerable.Empty<OrderCreatedItem>();

        var order = new Order
        {
            OrderId = msg.OrderId,
            CustomerId = msg.CustomerId,
            CreatedAtUtc = DateTime.UtcNow,
            Items = items.Select(i => new OrderItem
            {
                Product = i.Product,
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList()
        };

        await _repo.UpsertAsync(order, context.CancellationToken);
    }

}
