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
        [Authorize(Roles = "Backoffice,Operator")]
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

        [HttpGet("owner/{nic}")]
        public async Task<IActionResult> GetByOwnerNIC(string nic)
        {
            var bookings = await _service.GetByOwnerNICAsync(nic);
            return Ok(bookings);
        }

        [HttpGet("station/{stationId}")]
        public async Task<IActionResult> GetByStationId(string stationId)
        {
            var bookings = await _service.GetByStationIdAsync(stationId);
            return Ok(bookings);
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

        [HttpPatch("{id}/cancel")]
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

        [HttpPatch("{id}/confirm")]
        [Authorize(Roles = "Backoffice,Operator")]
        public async Task<IActionResult> Confirm(string id)
        {
            try
            {
                await _service.ConfirmAsync(id);
                return Ok(new { message = "Booking confirmed successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{id}/complete")]
        [Authorize(Roles = "Backoffice,Operator")]
        public async Task<IActionResult> Complete(string id)
        {
            try
            {
                await _service.CompleteAsync(id);
                return Ok(new { message = "Booking completed successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
