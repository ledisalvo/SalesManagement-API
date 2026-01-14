using SalesManagement.Domain.Entities;

namespace SalesManagement.Application
{
    public interface ICustomerRepository
    {
        Task AddAsync(Customer customer);
        Task<Customer?> GetByIdAsync(Guid id);
        Task<bool> ExistsByEmailAsync(string email);
    }

}
