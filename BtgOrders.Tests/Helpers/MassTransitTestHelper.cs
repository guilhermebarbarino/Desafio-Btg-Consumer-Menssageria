using MassTransit;
using Moq;
using System.Threading;

namespace BtgOrders.Tests.Helpers;

public static class MassTransitTestHelper
{
    public static Mock<ConsumeContext<T>> CreateContext<T>(
        T message,
        CancellationToken cancellationToken = default)
        where T : class
    {
        var ctx = new Mock<ConsumeContext<T>>(MockBehavior.Strict);

        ctx.SetupGet(x => x.Message).Returns(message);
        ctx.SetupGet(x => x.CancellationToken).Returns(cancellationToken);

        return ctx;
    }
}
