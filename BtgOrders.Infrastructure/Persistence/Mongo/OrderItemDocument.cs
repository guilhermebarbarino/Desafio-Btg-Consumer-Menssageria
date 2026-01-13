using MongoDB.Bson.Serialization.Attributes;
using System.Diagnostics.CodeAnalysis;

namespace BtgOrders.Infrastructure.Persistence.Mongo
{
    [ExcludeFromCodeCoverage]
    public sealed class OrderItemDocument
    {
        [BsonElement("product")]
        public string Product { get; set; } = default!;

        [BsonElement("quantity")]
        public int Quantity { get; set; }

        [BsonElement("price")]
        public decimal Price { get; set; }
    }
}
