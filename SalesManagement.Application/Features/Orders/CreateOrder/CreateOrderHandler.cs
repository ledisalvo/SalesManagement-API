using SalesManagement.Application.Exceptions;
using SalesManagement.Domain.Entities;
using MediatR;

namespace SalesManagement.Application.Features.Orders.CreateOrder
{
    public class CreateOrderHandler
    : IRequestHandler<CreateOrderCommand, Guid>
    {
        private readonly ICustomerRepository _customerRepo;
        private readonly IProductRepository _productRepo;
        private readonly IOrderRepository _orderRepo;

        public CreateOrderHandler(
            ICustomerRepository customerRepo,
            IProductRepository productRepo,
            IOrderRepository orderRepo)
        {
            _customerRepo = customerRepo;
            _productRepo = productRepo;
            _orderRepo = orderRepo;
        }

        public async Task<Guid> Handle(
            CreateOrderCommand request,
            CancellationToken cancellationToken)
        {
            var customer = await _customerRepo.GetByIdAsync(request.CustomerId);
            if (customer is null)
                throw new NotFoundException("Customer not found");

            var order = new Order(request.CustomerId);

            foreach (var item in request.Items)
            {
                var product = await _productRepo.GetByIdAsync(item.ProductId);
                if (product is null)
                    throw new NotFoundException("Product not found");

                product.DecreaseStock(item.Quantity);

                order.AddItem(
                    product.Id,
                    item.Quantity,
                    product.Price
                );
            }

            order.CalculateTotal();

            await _orderRepo.AddAsync(order);

            return order.Id;
        }
    }

}
