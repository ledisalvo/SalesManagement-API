using MediatR;

namespace SalesManagement.Application.Features.Customer.GetCustomerById
{
    public record GetCustomerByIdQuery(Guid CustomerId)
        : IRequest<CustomerDetailDto>;

}
