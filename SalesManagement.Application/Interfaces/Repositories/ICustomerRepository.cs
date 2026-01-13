namespace SalesManagement.Application
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByIdAsync(Guid id);
    }

}
