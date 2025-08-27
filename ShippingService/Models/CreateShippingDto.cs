namespace ShippingService.Models
{
    public class CreateShippingDto
    {
        public int OrderId { get; set; }
        public string Address { get; set; } = default!;
    }
}