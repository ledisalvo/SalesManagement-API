using MediatR;

namespace SalesManagement.Application.Features.Orders.CreateOrder
{
    public record CreateOrderCommand(
        Guid CustomerId,
        List<CreateOrderItemDto> Items
    ) : IRequest<Guid>;

}
