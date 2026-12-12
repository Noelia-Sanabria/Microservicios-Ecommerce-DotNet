using Customer.Domain.Interfaces;

namespace Customer.Application.UseCases
{
    public class DeleteCustomer
    {
        private readonly ICustomerRepository _repository;

        public DeleteCustomer(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            var customer = await _repository.GetByIdAsync(id);

            if (customer == null || customer.IsDeleted)
                return false;

            return await _repository.DeleteAsync(id);
        }
    }
}