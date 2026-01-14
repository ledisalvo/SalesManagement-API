namespace SalesManagement.Application.Features.Orders.GetCustomerOrders
{
    public class CustomerOrderItemDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

}
