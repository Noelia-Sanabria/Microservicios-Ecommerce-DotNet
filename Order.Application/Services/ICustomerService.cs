using Order.Application.DTOs;

namespace Order.Application.Services
{
    public interface ICustomerService
    {
        Task<CustomerDto?> GetCustomerByIdAsync(int id);
    }
}