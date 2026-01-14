using MediatR;
using SalesManagement.Application.Exceptions;

namespace SalesManagement.Application.Features.Customer.CreateCustomer
{
    public class CreateCustomerHandler
    : IRequestHandler<CreateCustomerCommand, Guid>
    {
        private readonly ICustomerRepository _customerRepo;

        public CreateCustomerHandler(ICustomerRepository customerRepo)
        {
            _customerRepo = customerRepo;
        }

        public async Task<Guid> Handle(
            CreateCustomerCommand request,
            CancellationToken cancellationToken)
        {
            var exists = await _customerRepo.ExistsByEmailAsync(request.Email);
            if (exists)
                throw new BusinessException("Email already exists");

            var customer = new Domain.Entities.Customer(
                request.Name,
                request.Email,
                request.PhoneNumber
            );

            await _customerRepo.AddAsync(customer);

            return customer.Id;
        }
    }

}
