using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Diagnostics.CodeAnalysis;

namespace BtgOrders.Infrastructure.Persistence.Mongo;

[ExcludeFromCodeCoverage]
public sealed class OrderDocument
{
    [BsonId]
    [BsonIgnoreIfDefault] // <- chave do fix
    public ObjectId Id { get; set; }

    [BsonElement("orderId")]
    public string OrderId { get; set; } = default!;

    [BsonElement("customerId")]
    public string CustomerId { get; set; } = default!;

    [BsonElement("createdAtUtc")]
    public DateTime CreatedAtUtc { get; set; }

    [BsonElement("items")]
    public List<OrderItemDocument> Items { get; set; } = new();

    [BsonElement("total")]
    public decimal Total { get; set; }
}
