using AutoMapper;
using Order.Application.DTOs;
using Order.Domain.Interfaces;

namespace Order.Application.UseCases
{
    public class GetOrderById
    {
        private readonly IOrderRepository _repository;
        private readonly IMapper _mapper;

        public GetOrderById(
            IOrderRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<OrderDto?> ExecuteAsync(int id)
        {
            var order = await _repository.GetByIdAsync(id);

            if (order == null)
                return null;

            return _mapper.Map<OrderDto>(order);
        }
    }
}