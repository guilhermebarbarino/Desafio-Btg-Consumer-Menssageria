using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BtgOrders.Application.Abstractions;
using BtgOrders.Application.Messages;
using BtgOrders.Domain.Entities;
using BtgOrders.Infrastructure.Messaging;
using BtgOrders.Tests.Helpers;
using Moq;
using Xunit;

namespace BtgOrders.Tests.Infrastructure.Messaging;

public sealed class OrderCreatedConsumerTests
{
    private readonly Mock<IOrdersRepository> _repo = new(MockBehavior.Strict);

    private OrderCreatedConsumer CreateSut() => new(_repo.Object);

    [Theory]
    [InlineData(null, "cust-1")]
    [InlineData("", "cust-1")]
    [InlineData("   ", "cust-1")]
    [InlineData("ord-1", null)]
    [InlineData("ord-1", "")]
    [InlineData("ord-1", "   ")]
    public async Task Consume_WhenMessageInvalid_DoesNotUpsert(string? orderId, string? customerId)
    {
        // Arrange
        var msg = new OrderCreatedMessage
        {
            OrderId = orderId!,
            CustomerId = customerId!,
            Items = new List<OrderCreatedItem>
            {
                new() { Product = "p1", Quantity = 1, Price = 10m }
            }
        };

        var ctx = MassTransitTestHelper.CreateContext(msg, CancellationToken.None);
        var sut = CreateSut();

        // Act
        await sut.Consume(ctx.Object);

        // Assert
        _repo.Verify(r => r.UpsertAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
        _repo.VerifyNoOtherCalls();

        ctx.VerifyGet(x => x.Message, Times.AtLeastOnce);
    }

    [Fact]
    public async Task Consume_WhenValid_UpsertsMappedOrder_WithItems_AndUsesContextToken()
    {
        // Arrange
        var msg = new OrderCreatedMessage
        {
            OrderId = "ord-123",
            CustomerId = "cust-123",
            Items = new List<OrderCreatedItem>
            {
                new() { Product = "p1", Quantity = 2, Price = 10m },
                new() { Product = "p2", Quantity = 1, Price = 100.50m },
            }
        };

        using var cts = new CancellationTokenSource();
        var ct = cts.Token;

        var ctx = MassTransitTestHelper.CreateContext(msg, ct);

        Order? captured = null;

        _repo.Setup(r => r.UpsertAsync(It.IsAny<Order>(), ct))
             .Callback<Order, CancellationToken>((o, _) => captured = o)
             .Returns(Task.CompletedTask);

        var sut = CreateSut();

        // Act
        await sut.Consume(ctx.Object);

        // Assert
        _repo.Verify(r => r.UpsertAsync(It.IsAny<Order>(), ct), Times.Once);
        _repo.VerifyNoOtherCalls();

        Assert.NotNull(captured);
        Assert.Equal("ord-123", captured!.OrderId);
        Assert.Equal("cust-123", captured.CustomerId);

        // CreatedAtUtc é DateTime.UtcNow no consumer: valida “janela” em vez de valor exato
        Assert.True(
            captured.CreatedAtUtc <= DateTime.UtcNow.AddSeconds(1) &&
            captured.CreatedAtUtc >= DateTime.UtcNow.AddMinutes(-1),
            "CreatedAtUtc deveria estar próximo de DateTime.UtcNow");

        Assert.NotNull(captured.Items);
        Assert.Equal(2, captured.Items.Count);

        var i1 = captured.Items[0];
        Assert.Equal("p1", i1.Product);
        Assert.Equal(2, i1.Quantity);
        Assert.Equal(10m, i1.Price);

        var i2 = captured.Items[1];
        Assert.Equal("p2", i2.Product);
        Assert.Equal(1, i2.Quantity);
        Assert.Equal(100.50m, i2.Price);

        ctx.VerifyGet(x => x.Message, Times.AtLeastOnce);
        ctx.VerifyGet(x => x.CancellationToken, Times.AtLeastOnce);
    }

    [Fact]
    public async Task Consume_WhenValid_AndItemsNull_UpsertsWithEmptyItems()
    {
        // Arrange
        var msg = new OrderCreatedMessage
        {
            OrderId = "ord-1",
            CustomerId = "cust-1",
            Items = null!
        };

        var ctx = MassTransitTestHelper.CreateContext(msg, CancellationToken.None);

        Order? captured = null;

        _repo.Setup(r => r.UpsertAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
             .Callback<Order, CancellationToken>((o, _) => captured = o)
             .Returns(Task.CompletedTask);

        var sut = CreateSut();

        // Act
        await sut.Consume(ctx.Object);

        // Assert
        _repo.Verify(r => r.UpsertAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Once);
        _repo.VerifyNoOtherCalls();

        Assert.NotNull(captured);
        Assert.NotNull(captured!.Items);
        Assert.Empty(captured.Items);
    }

}
