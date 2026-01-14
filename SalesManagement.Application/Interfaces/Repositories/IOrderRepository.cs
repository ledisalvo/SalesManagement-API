using SalesManagement.Domain.Entities;

namespace SalesManagement.Application
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order);
        Task<Order?> GetByIdAsync(Guid id);
        Task UpdateAsync(Order order);
        Task<List<Order>> GetByCustomerIdAsync(Guid customerId);
    }

}
