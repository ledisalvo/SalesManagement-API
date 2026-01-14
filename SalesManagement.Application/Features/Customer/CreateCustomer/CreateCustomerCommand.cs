using MediatR;

namespace SalesManagement.Application.Features.Customer.CreateCustomer
{
    public record CreateCustomerCommand(
        string Name,
        string Email,
        string? PhoneNumber
    ) : IRequest<Guid>;

}
