using AutoMapper;
using Customer.Application.DTOs;
using Customer.Domain.Interfaces;

namespace Customer.Application.UseCases
{
    public class GetCustomerById
    {
        private readonly ICustomerRepository _repository;
        private readonly IMapper _mapper;

        public GetCustomerById(
            ICustomerRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<CustomerDto?> ExecuteAsync(int id)
        {
            var customer = await _repository.GetByIdAsync(id);

            if (customer == null || customer.IsDeleted)
                return null;

            return _mapper.Map<CustomerDto>(customer);
        }
    }
}