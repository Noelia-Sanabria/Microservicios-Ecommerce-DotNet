using AutoMapper;
using Customer.Application.DTOs;
using Customer.Domain.ValueObjects;
using CustomerEntity = Customer.Domain.Entities.Customer;

namespace Customer.Application.Mappings
{
    public class CustomerMapping : Profile
    {
        public CustomerMapping()
        {
            CreateMap<CustomerEntity, CustomerDto>();
            CreateMap<CustomerRequestDto, CustomerEntity>();

            CreateMap<Address, AddressDto>();
            CreateMap<AddressDto, Address>();
        }
    }
}