using SalesManagement.Domain.Entities;

namespace SalesManagement.Application
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(Guid id);
    }

}
