using MediatR;
using SalesManagement.Application.Exceptions;

namespace SalesManagement.Application.Features.Orders.ChangeOrderStatus
{
    public class ChangeOrderStatusHandler
    : IRequestHandler<ChangeOrderStatusCommand>
    {
        private readonly IOrderRepository _orderRepo;

        public ChangeOrderStatusHandler(IOrderRepository orderRepo)
        {
            _orderRepo = orderRepo;
        }

        public async Task Handle(
            ChangeOrderStatusCommand request,
            CancellationToken cancellationToken)
        {
            var order = await _orderRepo.GetByIdAsync(request.OrderId);

            if (order is null)
                throw new NotFoundException("Order not found");

            order.ChangeStatus(request.NewStatus);

            await _orderRepo.UpdateAsync(order);
        }
    }

}
