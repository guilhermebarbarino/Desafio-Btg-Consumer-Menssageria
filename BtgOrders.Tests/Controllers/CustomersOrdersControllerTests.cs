using BtgOrders.Api.Controllers;
using BtgOrders.Application.Abstractions;
using BtgOrders.Domain.Entities;
using BtgOrders.Tests.Helpers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

public sealed class CustomersOrdersControllerTests
{
    private readonly Mock<IOrdersRepository> _repo = new(MockBehavior.Strict);

    private CustomersOrdersController CreateSut()
        => new CustomersOrdersController(_repo.Object);

    [Fact]
    public async Task GetOrders_ReturnsOk_WithDataAndPagination()
    {
        var customerId = "cust-123";
        var page = 1;
        var pageSize = 10;

        IReadOnlyList<Order> orders = new List<Order>
        {
            DomainTestFactory.CreateOrder(
                "ord-1",
                customerId,
                DateTime.UtcNow,
                120.50m,
                new[]
                {
                    DomainTestFactory.CreateItem("p1", 2, 10m),
                    DomainTestFactory.CreateItem("p2", 1, 100.50m)
                })
        };

        _repo.Setup(r => r.GetByCustomerAsync(customerId, page, pageSize, It.IsAny<CancellationToken>()))
             .ReturnsAsync(orders);

        _repo.Setup(r => r.CountByCustomerAsync(customerId, It.IsAny<CancellationToken>()))
             .ReturnsAsync(11);

        var sut = CreateSut();

        var result = await sut.GetOrders(customerId, page, pageSize);

        var ok = Assert.IsType<OkObjectResult>(result);
        var json = JsonAssertHelper.ToJson(ok.Value);

        Assert.Equal(11, json.GetProperty("pagination").GetProperty("totalItems").GetInt32());
    }
}
