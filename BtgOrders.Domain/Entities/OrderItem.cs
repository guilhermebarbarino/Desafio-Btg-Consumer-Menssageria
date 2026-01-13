using System.Diagnostics.CodeAnalysis;

namespace BtgOrders.Domain.Entities;

[ExcludeFromCodeCoverage]
public sealed class OrderItem
{
    public string Product { get; init; } = default!;
    public int Quantity { get; init; }
    public decimal Price { get; init; }
}
