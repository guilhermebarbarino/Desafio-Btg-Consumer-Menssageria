using System.Diagnostics.CodeAnalysis;

namespace BtgOrders.Infrastructure.Persistence.Mongo;

[ExcludeFromCodeCoverage]
public sealed class MongoSettings
{
    public string ConnectionString { get; init; } = default!;
    public string Database { get; init; } = "ordersdb";
    public string OrdersCollection { get; init; } = "orders";
}
