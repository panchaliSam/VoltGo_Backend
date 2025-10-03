using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _service;

        public BookingController(IBookingService service) => _service = service;

        [HttpPost]
        [Authorize(Roles = "Backoffice,Operator")]
        public async Task<IActionResult> Create([FromBody] Booking booking)
        {
            try
            {
                await _service.CreateAsync(booking);
                return Ok(new { message = "Booking created successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var bookings = await _service.GetAllAsync();
            return Ok(bookings);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var booking = await _service.GetByIdAsync(id);
            return booking == null
                ? NotFound(new { message = "Booking not found" })
                : Ok(booking);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Backoffice,Operator")]
        public async Task<IActionResult> Update(string id, [FromBody] Booking booking)
        {
            try
            {
                await _service.UpdateAsync(id, booking);
                return Ok(new { message = "Booking updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Backoffice,Operator")]
        public async Task<IActionResult> Cancel(string id)
        {
            try
            {
                await _service.CancelAsync(id);
                return Ok(new { message = "Booking cancelled successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
