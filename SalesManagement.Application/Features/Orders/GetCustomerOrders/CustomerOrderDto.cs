using SalesManagement.Domain.Enums;

namespace SalesManagement.Application.Features.Orders.GetCustomerOrders
{
    public class CustomerOrderDto
    {
        public Guid OrderId { get; set; }
        public DateTime CreatedAt { get; set; }
        public OrderStatus Status { get; set; }
        public decimal TotalAmount { get; set; }
        public List<CustomerOrderItemDto> Items { get; set; } = new();
    }

}
