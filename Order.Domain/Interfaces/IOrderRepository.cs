using OrderEntity = Order.Domain.Aggregates.Order;

namespace Order.Domain.Interfaces
{
    public interface IOrderRepository
    {
        Task<OrderEntity> CreateAsync(OrderEntity order);

        Task<List<OrderEntity>> GetAsync();

        Task<OrderEntity?> GetByIdAsync(int id);
    }
}