using System.Diagnostics.CodeAnalysis;

namespace BtgOrders.Application.Messages
{
    [ExcludeFromCodeCoverage]
    public sealed class OrderCreatedItem
    {
        public string Product { get; init; } = default!;
        public int Quantity { get; init; }
        public decimal Price { get; init; }
    }
}
