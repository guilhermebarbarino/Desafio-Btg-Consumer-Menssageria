using BtgOrders.Domain.Entities;

namespace BtgOrders.Application.Abstractions;

public interface IOrdersRepository
{
    Task UpsertAsync(Order order, CancellationToken ct);

    Task<IReadOnlyList<Order>> GetByCustomerAsync(string customerId, int page, int pageSize, CancellationToken ct);
    Task<long> CountByCustomerAsync(string customerId, CancellationToken ct);
    Task<Order?> GetByCustomerAndOrderIdAsync(string customerId, string orderId, CancellationToken ct);
}
