using MediatR;

namespace SalesManagement.Application.Features.Orders.GetCustomerOrders
{
    public class GetCustomerOrdersHandler
    : IRequestHandler<GetCustomerOrdersQuery, List<CustomerOrderDto>>
    {
        private readonly IOrderRepository _orderRepo;

        public GetCustomerOrdersHandler(IOrderRepository orderRepo)
        {
            _orderRepo = orderRepo;
        }

        public async Task<List<CustomerOrderDto>> Handle(
            GetCustomerOrdersQuery request,
            CancellationToken cancellationToken)
        {
            var orders = await _orderRepo
                .GetByCustomerIdAsync(request.CustomerId);

            return orders.Select(o => new CustomerOrderDto
            {
                OrderId = o.Id,
                CreatedAt = o.CreatedAt,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                Items = o.Items.Select(i => new CustomerOrderItemDto
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            }).ToList();
        }
    }

}
