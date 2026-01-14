using MediatR;
using SalesManagement.Domain.Enums;

namespace SalesManagement.Application.Features.Orders.ChangeOrderStatus
{
    public record ChangeOrderStatusCommand(
        Guid OrderId,
        OrderStatus NewStatus
    ) : IRequest;

}
