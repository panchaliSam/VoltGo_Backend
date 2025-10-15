// ============================================================================
// File: StationController.cs
// Description: API controller for charging station management operations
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
    /// Controller for managing charging stations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class StationController : ControllerBase
    {
        private readonly IStationService _service;

        /// <summary>
        /// Initializes a new instance of the StationController class
        /// </summary>
        /// <param name="service">Station service for station operations</param>
        public StationController(IStationService service) => _service = service;

        /// <summary>
        /// Creates a new charging station
        /// </summary>
        /// <param name="station">Charging station data</param>
        /// <returns>Success message</returns>
        [HttpPost]
        [Authorize(Roles = "BACKOFFICE_OPERATOR")]
        public async Task<IActionResult> Create([FromBody] ChargingStation station)
        {
            await _service.CreateAsync(station);
            return Ok(new { message = "Station created successfully" });
        }

        /// <summary>
        /// Retrieves all charging stations
        /// </summary>
        /// <returns>Collection of all charging stations</returns>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var stations = await _service.GetAllAsync();
            return Ok(stations);
        }

        /// <summary>
        /// Retrieves a specific charging station by ID
        /// </summary>
        /// <param name="id">Station ID</param>
        /// <returns>Charging station object if found</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var station = await _service.GetByIdAsync(id);
            return station == null
                ? NotFound(new { message = "Station not found" })
                : Ok(station);
        }

        /// <summary>
        /// Updates an existing charging station
        /// </summary>
        /// <param name="id">Station ID</param>
        /// <param name="station">Updated station data</param>
        /// <returns>Success message</returns>
        [HttpPut("{id}")]
        [Authorize(Roles = "BACKOFFICE_OPERATOR")]
        public async Task<IActionResult> Update(string id, [FromBody] ChargingStation station)
        {
            await _service.UpdateAsync(id, station);
            return Ok(new { message = "Station updated successfully" });
        }

        /// <summary>
        /// Deactivates a charging station if no active bookings exist
        /// </summary>
        /// <param name="id">Station ID</param>
        /// <returns>Success or error message</returns>
        [HttpPatch("{id}/deactivate")]
        [Authorize(Roles = "BACKOFFICE_OPERATOR")]
        public async Task<IActionResult> Deactivate(string id)
        {
            try
            {
                await _service.DeactivateAsync(id);
                return Ok(new { message = "Station deactivated" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Deletes a charging station from the system
        /// </summary>
        /// <param name="id">Station ID</param>
        /// <returns>Success message</returns>
        [HttpDelete("{id}")]
        [Authorize(Roles = "BACKOFFICE_OPERATOR")]
        public async Task<IActionResult> Delete(string id)
        {
            await _service.DeleteAsync(id);
            return Ok(new { message = "Station deleted successfully" });
        }
    }
}

