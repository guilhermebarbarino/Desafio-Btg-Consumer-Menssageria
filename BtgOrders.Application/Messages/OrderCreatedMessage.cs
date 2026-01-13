using System.Diagnostics.CodeAnalysis;

namespace BtgOrders.Application.Messages;

[ExcludeFromCodeCoverage]
public sealed class OrderCreatedMessage
{
    public string OrderId { get; init; } = default!;
    public string CustomerId { get; init; } = default!;
    public List<OrderCreatedItem> Items { get; init; } = new();
}

