using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SlotController : ControllerBase
    {
        private readonly ISlotService _slotService;

        public SlotController(ISlotService slotService)
        {
            _slotService = slotService;
        }

        [HttpGet]
        [Authorize(Roles = "BackOffice")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var slots = await _slotService.GetAllAsync();
                return Ok(slots);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            try
            {
                var slot = await _slotService.GetByIdAsync(id);
                if (slot == null)
                    return NotFound(new { message = "Slot not found" });

                return Ok(slot);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("station/{stationId}")]
        public async Task<IActionResult> GetByStationId(string stationId)
        {
            try
            {
                var slots = await _slotService.GetByStationIdAsync(stationId);
                return Ok(slots);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableSlots([FromQuery] string stationId, [FromQuery] DateTime startTime, [FromQuery] DateTime endTime)
        {
            try
            {
                var slots = await _slotService.GetAvailableSlotsAsync(stationId, startTime, endTime);
                return Ok(slots);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        [Authorize(Roles = "BackOffice")]
        public async Task<IActionResult> Create([FromBody] Slot slot)
        {
            try
            {
                var createdSlot = await _slotService.CreateAsync(slot);
                if (createdSlot == null)
                    return BadRequest(new { message = "Failed to create slot" });

                return CreatedAtAction(nameof(GetById), new { id = createdSlot.Id }, createdSlot);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "BackOffice")]
        public async Task<IActionResult> Update(string id, [FromBody] Slot slot)
        {
            try
            {
                var updatedSlot = await _slotService.UpdateAsync(id, slot);
                if (updatedSlot == null)
                    return NotFound(new { message = "Slot not found" });

                return Ok(updatedSlot);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "BackOffice")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                var result = await _slotService.DeleteAsync(id);
                if (!result)
                    return NotFound(new { message = "Slot not found" });

                return Ok(new { message = "Slot deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}

