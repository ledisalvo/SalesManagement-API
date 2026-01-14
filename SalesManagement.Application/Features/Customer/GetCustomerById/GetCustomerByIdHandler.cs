using MediatR;
using SalesManagement.Application.Exceptions;
using SalesManagement.Application.Features.Orders.GetCustomerOrders;

namespace SalesManagement.Application.Features.Customer.GetCustomerById
{
    public class GetCustomerByIdHandler
        : IRequestHandler<GetCustomerByIdQuery, CustomerDetailDto>
    {
        private readonly ICustomerRepository _customerRepo;
        private readonly IOrderRepository _orderRepo;

        public GetCustomerByIdHandler(
            ICustomerRepository customerRepo,
            IOrderRepository orderRepo)
        {
            _customerRepo = customerRepo;
            _orderRepo = orderRepo;
        }

        public async Task<CustomerDetailDto> Handle(
            GetCustomerByIdQuery request,
            CancellationToken cancellationToken)
        {
            var customer = await _customerRepo.GetByIdAsync(request.CustomerId);
            if (customer is null)
                throw new NotFoundException("Customer not found");

            var orders = await _orderRepo.GetByCustomerIdAsync(customer.Id);

            return new CustomerDetailDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                Orders = orders.Select(o => new CustomerOrderDto
                {
                    OrderId = o.Id,
                    CreatedAt = o.CreatedAt,
                    Status = o.Status,
                    TotalAmount = o.TotalAmount
                }).ToList()
            };
        }
    }

}
