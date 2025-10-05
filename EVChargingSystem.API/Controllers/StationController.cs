using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StationController : ControllerBase
    {
        private readonly IStationService _service;

        public StationController(IStationService service) => _service = service;

        [HttpPost]
        [Authorize(Roles = "BackOffice")]
        public async Task<IActionResult> Create([FromBody] ChargingStation station)
        {
            await _service.CreateAsync(station);
            return Ok(new { message = "Station created successfully" });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var stations = await _service.GetAllAsync();
            return Ok(stations);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var station = await _service.GetByIdAsync(id);
            return station == null
                ? NotFound(new { message = "Station not found" })
                : Ok(station);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "BackOffice")]
        public async Task<IActionResult> Update(string id, [FromBody] ChargingStation station)
        {
            await _service.UpdateAsync(id, station);
            return Ok(new { message = "Station updated successfully" });
        }

        [HttpPatch("{id}/deactivate")]
        [Authorize(Roles = "BackOffice")]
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

        [HttpDelete("{id}")]
        [Authorize(Roles = "BackOffice")]
        public async Task<IActionResult> Delete(string id)
        {
            await _service.DeleteAsync(id);
            return Ok(new { message = "Station deleted successfully" });
        }
    }
}

