using AutoMapper;
using Customer.Application.DTOs;
using Customer.Domain.Interfaces;

namespace Customer.Application.UseCases
{
    public class GetCustomers
    {
        private readonly ICustomerRepository _repository;
        private readonly IMapper _mapper;

        public GetCustomers(
            ICustomerRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<CustomerDto>> ExecuteAsync()
        {
            var customers = await _repository.GetAsync();

            var activeCustomers = customers
                .Where(c => !c.IsDeleted)
                .ToList();

            return _mapper.Map<List<CustomerDto>>(activeCustomers);
        }
    }
}