using BtgOrders.Application.Abstractions;
using BtgOrders.Domain.Entities;
using MongoDB.Driver;

namespace BtgOrders.Infrastructure.Persistence.Mongo;

public sealed class MongoOrdersRepository : IOrdersRepository
{
    private readonly IMongoCollection<OrderDocument> _orders;

    public MongoOrdersRepository(IMongoClient client, MongoSettings settings)
    {
        var db = client.GetDatabase(settings.Database);
        _orders = db.GetCollection<OrderDocument>(settings.OrdersCollection);
    }

    public async Task UpsertAsync(Order order, CancellationToken ct)
    {
        var doc = new OrderDocument
        {
            OrderId = order.OrderId,
            CustomerId = order.CustomerId,
            CreatedAtUtc = order.CreatedAtUtc,
            Items = order.Items.Select(i => new OrderItemDocument
            {
                Product = i.Product,
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList(),
            Total = order.Total
        };

        var filter = Builders<OrderDocument>.Filter.Eq(x => x.OrderId, order.OrderId);
        await _orders.ReplaceOneAsync(filter, doc, new ReplaceOptions { IsUpsert = true }, ct);
    }

    public async Task<IReadOnlyList<Order>> GetByCustomerAsync(string customerId, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(page, 0);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var filter = Builders<OrderDocument>.Filter.Eq(x => x.CustomerId, customerId);

        var docs = await _orders.Find(filter)
            .SortByDescending(x => x.CreatedAtUtc)
            .Skip(page * pageSize)
            .Limit(pageSize)
            .ToListAsync(ct);

        return docs.Select(ToDomain).ToList();
    }

    public async Task<long> CountByCustomerAsync(string customerId, CancellationToken ct)
    {
        var filter = Builders<OrderDocument>.Filter.Eq(x => x.CustomerId, customerId);
        return await _orders.CountDocumentsAsync(filter, cancellationToken: ct);
    }

    public async Task<Order?> GetByCustomerAndOrderIdAsync(string customerId, string orderId, CancellationToken ct)
    {
        var filter = Builders<OrderDocument>.Filter.And(
            Builders<OrderDocument>.Filter.Eq(x => x.CustomerId, customerId),
            Builders<OrderDocument>.Filter.Eq(x => x.OrderId, orderId)
        );

        var doc = await _orders.Find(filter).FirstOrDefaultAsync(ct);
        return doc is null ? null : ToDomain(doc);
    }

    private static Order ToDomain(OrderDocument d) =>
        new()
        {
            OrderId = d.OrderId,
            CustomerId = d.CustomerId,
            CreatedAtUtc = d.CreatedAtUtc,
            Items = d.Items.Select(i => new OrderItem
            {
                Product = i.Product,
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList()
        };
}
