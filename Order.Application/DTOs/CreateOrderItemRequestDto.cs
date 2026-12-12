namespace Order.Application.DTOs
{
    public class CreateOrderRequestDto
    {
        public int CustomerId { get; set; }

        public List<CreateOrderItemRequestDto> Items { get; set; }
    }
}
