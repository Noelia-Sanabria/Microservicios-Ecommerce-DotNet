using AutoMapper;
using Customer.Application.DTOs;
using Customer.Domain.Interfaces;

namespace Customer.Application.UseCases
{
    public class UpdateCustomer
    {
        private readonly ICustomerRepository _repository;
        private readonly IMapper _mapper;

        public UpdateCustomer(
            ICustomerRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<CustomerDto?> ExecuteAsync(
            int id,
            CustomerRequestDto request)
        {
            var customer = await _repository.GetByIdAsync(id);

            if (customer == null || customer.IsDeleted)
                return null;

            _mapper.Map(request, customer);

            var updatedCustomer = await _repository.UpdateAsync(customer);

            return _mapper.Map<CustomerDto>(updatedCustomer);
        }
    }
}
