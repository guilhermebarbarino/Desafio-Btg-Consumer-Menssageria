using System.Diagnostics.CodeAnalysis;

namespace BtgOrders.Domain.Entities;

[ExcludeFromCodeCoverage]
public sealed class Order
{
    public string OrderId { get; init; } = default!;
    public string CustomerId { get; init; } = default!;
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;

    public IReadOnlyList<OrderItem> Items { get; init; } = Array.Empty<OrderItem>();

    public decimal Total => Items.Sum(i => i.Price * i.Quantity);
}
