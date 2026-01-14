using FluentAssertions;
using Moq;
using SalesManagement.Application.Features.Orders.ChangeOrderStatus;
using SalesManagement.Domain.Entities;
using SalesManagement.Domain.Enums;

namespace SalesManagement.Application.Tests
{
    public class ChangeOrderStatusHandlerTests
    {
        [Fact]
        public async Task Should_Change_Status_From_Pending_To_Paid()
        {
            var order = new Order(Guid.NewGuid());

            var repo = new Mock<IOrderRepository>();
            repo.Setup(x => x.GetByIdAsync(order.Id))
                .ReturnsAsync(order);

            var handler = new ChangeOrderStatusHandler(repo.Object);

            await handler.Handle(
                new ChangeOrderStatusCommand(order.Id, OrderStatus.Paid),
                CancellationToken.None);

            order.Status.Should().Be(OrderStatus.Paid);
        }
    }

}