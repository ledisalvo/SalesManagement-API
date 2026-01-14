using MediatR;

namespace SalesManagement.Application.Features.Orders.GetCustomerOrders
{
    public record GetCustomerOrdersQuery(Guid CustomerId)
    : IRequest<List<CustomerOrderDto>>;
}
