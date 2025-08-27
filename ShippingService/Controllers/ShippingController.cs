using Microsoft.AspNetCore.Mvc;
using ShippingService.Data;
using ShippingService.Models;

namespace ShippingService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShippingController : ControllerBase
    {
        private readonly ShippingDbContext _db;

        public ShippingController(ShippingDbContext db)
        {
            _db = db;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateShippingDto dto)
        {
            var ship = new Shipping
            {
                OrderId = dto.OrderId,
                Address = dto.Address
            };
            _db.Shippings.Add(ship);
            await _db.SaveChangesAsync();

            return Ok(ship);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var ship = await _db.Shippings.FindAsync(id);
            if (ship == null) return NotFound();
            return Ok(ship);
        }
    }
}