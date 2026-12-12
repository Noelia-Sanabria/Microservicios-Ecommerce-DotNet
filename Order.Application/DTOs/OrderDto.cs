namespace Order.Application.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }

        public DateTime Fecha { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; }

        public decimal Total { get; set; }

        public List<OrderItemDto> Items { get; set; }
    }
}