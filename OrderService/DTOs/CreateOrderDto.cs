namespace OrderService.DTOs
{
    // incoming payload to create an order
    public class CreateOrderDto
    {
        public string CustomerName { get; set; } = default!;
        public decimal Total { get; set; }
    }
}
