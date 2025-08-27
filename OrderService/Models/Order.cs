namespace OrderService.Models
{
    // local EF Core entity
    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = default!;
        public decimal Total { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}