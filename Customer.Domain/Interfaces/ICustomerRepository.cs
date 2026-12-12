using CustomerEntity = Customer.Domain.Entities.Customer;

namespace Customer.Domain.Interfaces
{
    public interface ICustomerRepository
    {
        Task<CustomerEntity> CreateAsync(CustomerEntity customer);

        Task<bool> DeleteAsync(int id);

        Task<List<CustomerEntity>> GetAsync();

        Task<CustomerEntity?> GetByIdAsync(int id);

        Task<CustomerEntity> UpdateAsync(CustomerEntity customer);
    }
}
