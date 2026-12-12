using AutoMapper;
using Order.Application.DTOs;
using Order.Domain.Interfaces;

namespace Order.Application.UseCases
{
    public class GetOrders
    {
        private readonly IOrderRepository _repository;
        private readonly IMapper _mapper;

        public GetOrders(
            IOrderRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<OrderDto>> ExecuteAsync()
        {
            var orders = await _repository.GetAsync();

            return _mapper.Map<List<OrderDto>>(orders);
        }
    }
}