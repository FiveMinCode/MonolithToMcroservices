using Microsoft.AspNetCore.Mvc;
using PaymentService.Data;
using PaymentService.Models;

namespace PaymentService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly PaymentDbContext _db;

        public PaymentsController(PaymentDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> Process([FromBody] CreatePaymentDto dto)
        {
            // simple simulation of payment processing
            var payment = new Payment
            {
                OrderId = dto.OrderId,
                Amount = dto.Amount
            };
            _db.Payments.Add(payment);
            await _db.SaveChangesAsync();

            return Ok(new { payment.Id, payment.OrderId, payment.Amount });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var payment = await _db.Payments.FindAsync(id);
            if (payment == null) return NotFound();
            return Ok(payment);
        }
    }
}