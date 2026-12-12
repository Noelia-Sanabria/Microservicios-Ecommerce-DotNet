using AutoMapper;
using Order.Application.DTOs;
using Order.Domain.Entities;
using OrderEntity = Order.Domain.Aggregates.Order;

namespace Order.Application.Mappings
{
    public class OrderMapping : Profile
    {
        public OrderMapping()
        {
            CreateMap<OrderEntity, OrderDto>();

            CreateMap<OrderItem, OrderItemDto>();
        }
    }
}
