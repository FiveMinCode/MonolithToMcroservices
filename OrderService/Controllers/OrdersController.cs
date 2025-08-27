using Microsoft.AspNetCore.Mvc;
using OrderService.Data;
using OrderService.DTOs;
using OrderService.Models;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderDbContext _db;
        private readonly IHttpClientFactory _factory;

        public OrdersController(OrderDbContext db, IHttpClientFactory factory)
        {
            _db = db;
            _factory = factory;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
        {
            // persist order
            var order = new Order
            {
                CustomerName = dto.CustomerName,
                Total = dto.Total
            };
            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            // notify PaymentService
            var client = _factory.CreateClient();
            var paymentDto = new CreatePaymentDto
            {
                OrderId = order.Id,
                Amount = order.Total
            };
            await client.PostAsJsonAsync(
                "https://localhost:5002/api/payments",
                paymentDto);

            // return order + status
            var resultDto = new OrderCreatedDto
            {
                OrderId = order.Id,
                Total = order.Total
            };
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, resultDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _db.Orders.FindAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }
    }

    // local DTO for calling PaymentService
    internal class CreatePaymentDto
    {
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
    }
}