using Order.Domain.Entities;

namespace Order.Domain.Aggregates
{
    public class Order
    {
        public int Id { get; set; }

        public DateTime Fecha { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; }

        public decimal Total { get; set; }

        public List<OrderItem> Items { get; set; }
    }
}
