using SalesManagement.Application.Features.Orders.GetCustomerOrders;

namespace SalesManagement.Application.Features.Customer.GetCustomerById
{
    public class CustomerDetailDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public List<CustomerOrderDto> Orders { get; set; } = new();
    }

}
