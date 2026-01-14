using Moq;
using SalesManagement.Application.Features.Orders.GetCustomerOrders;
using SalesManagement.Domain.Entities;

namespace SalesManagement.Application.Tests.Orders
{
    public class GetCustomerOrdersHandlerTests
    {
        [Fact]
        public async Task Should_Return_Customer_Orders()
        {
            var customerId = Guid.NewGuid();

            var order = new Order(customerId);
            order.AddItem(Guid.NewGuid(), 2, 100);
            order.CalculateTotal();

            var repo = new Mock<IOrderRepository>();
            repo.Setup(x => x.GetByCustomerIdAsync(customerId))
                .ReturnsAsync(new List<Order> { order });

            var handler = new GetCustomerOrdersHandler(repo.Object);

            var result = await handler.Handle(
                new GetCustomerOrdersQuery(customerId),
                CancellationToken.None);

            Assert.Single(result);
            Assert.Equal(200, result.First().TotalAmount);
        }
    }

}
