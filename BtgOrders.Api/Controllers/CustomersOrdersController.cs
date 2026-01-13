using BtgOrders.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace BtgOrders.Api.Controllers;

[ApiController]
[Route("customers/{customerId}/orders")]
public sealed class CustomersOrdersController : ControllerBase
{
    private readonly IOrdersRepository _repo;

    public CustomersOrdersController(IOrdersRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> GetOrders(
        [FromRoute] string customerId,
        [FromQuery] int page = 0,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var data = await _repo.GetByCustomerAsync(customerId, page, pageSize, ct);
        var total = await _repo.CountByCustomerAsync(customerId, ct);

        return Ok(new
        {
            data = data.Select(o => new
            {
                orderId = o.OrderId,
                customerId = o.CustomerId,
                createdAtUtc = o.CreatedAtUtc,
                total = o.Total,
                items = o.Items.Select(i => new { product = i.Product, quantity = i.Quantity, price = i.Price })
            }),
            pagination = new
            {
                page,
                pageSize,
                totalItems = total,
                totalPages = (int)Math.Ceiling(total / (double)pageSize)
            }
        });
    }

    [HttpGet("count")]
    public async Task<IActionResult> Count([FromRoute] string customerId, CancellationToken ct)
    {
        var total = await _repo.CountByCustomerAsync(customerId, ct);
        return Ok(new { customerId, totalOrders = total });
    }

    [HttpGet("{orderId}")]
    public async Task<IActionResult> GetById([FromRoute] string customerId, [FromRoute] string orderId, CancellationToken ct)
    {
        var order = await _repo.GetByCustomerAndOrderIdAsync(customerId, orderId, ct);
        if (order is null) return NotFound();

        return Ok(new
        {
            orderId = order.OrderId,
            customerId = order.CustomerId,
            createdAtUtc = order.CreatedAtUtc,
            total = order.Total,
            items = order.Items.Select(i => new { product = i.Product, quantity = i.Quantity, price = i.Price })
        });
    }
}
