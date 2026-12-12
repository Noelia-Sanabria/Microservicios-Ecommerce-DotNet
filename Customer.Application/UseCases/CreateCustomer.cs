using AutoMapper;
using Customer.Application.DTOs;
using Customer.Domain.Interfaces;
using CustomerEntity = Customer.Domain.Entities.Customer;

namespace Customer.Application.UseCases
{
    public class CreateCustomer
    {
        private readonly ICustomerRepository _repository;
        private readonly IMapper _mapper;

        public CreateCustomer(
            ICustomerRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<CustomerDto> ExecuteAsync(CustomerRequestDto request)
        {
            var customer = _mapper.Map<CustomerEntity>(request);

            customer.FechaRegistro = DateTime.Now;

            var createdCustomer = await _repository.CreateAsync(customer);

            return _mapper.Map<CustomerDto>(createdCustomer);
        }
    }
}