// ============================================================================
// File: SlotController.cs
// Description: API controller for time slot management operations
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.API.Controllers
{
    /// <summary>
    /// Controller for managing charging time slots
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SlotController : ControllerBase
    {
        private readonly ISlotService _slotService;

        /// <summary>
        /// Initializes a new instance of the SlotController class
        /// </summary>
        /// <param name="slotService">Slot service for slot operations</param>
        public SlotController(ISlotService slotService)
        {
            _slotService = slotService;
        }

        /// <summary>
        /// Retrieves all slots from the system
        /// </summary>
        /// <returns>Collection of all slots</returns>
        [HttpGet]
        [Authorize(Roles = "BACKOFFICE_OPERATOR")]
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

        /// <summary>
        /// Retrieves a specific slot by ID
        /// </summary>
        /// <param name="id">Slot ID</param>
        /// <returns>Slot object if found</returns>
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

        /// <summary>
        /// Retrieves all slots for a specific charging station
        /// </summary>
        /// <param name="stationId">Station ID</param>
        /// <returns>Collection of slots for the specified station</returns>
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

        /// <summary>
        /// Retrieves available slots for a station within a time range
        /// </summary>
        /// <param name="stationId">Station ID</param>
        /// <param name="startTime">Start time of the range</param>
        /// <param name="endTime">End time of the range</param>
        /// <returns>Collection of available slots</returns>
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

        /// <summary>
        /// Creates a new time slot for a charging station
        /// </summary>
        /// <param name="slot">Slot data to create</param>
        /// <returns>Created slot object</returns>
        [HttpPost]
        [Authorize(Roles = "BACKOFFICE_OPERATOR")]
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

        /// <summary>
        /// Updates an existing slot
        /// </summary>
        /// <param name="id">Slot ID</param>
        /// <param name="slot">Updated slot data</param>
        /// <returns>Updated slot object</returns>
        [HttpPut("{id}")]
        [Authorize(Roles = "BACKOFFICE_OPERATOR")]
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

        /// <summary>
        /// Deletes a slot from the system
        /// </summary>
        /// <param name="id">Slot ID</param>
        /// <returns>Success message</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = "BACKOFFICE_OPERATOR")]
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

