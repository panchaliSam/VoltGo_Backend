using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EVOwnerController : ControllerBase
    {
        private readonly IEVOwnerService _service;

        public EVOwnerController(IEVOwnerService service) => _service = service;

        [HttpPost]
        [Authorize(Roles = "Backoffice")]
        public async Task<IActionResult> Create([FromBody] EVOwner owner)
        {
            await _service.CreateAsync(owner);
            return Ok(new { message = "EV Owner created successfully" });
        }

        [HttpGet]
        [Authorize(Roles = "Backoffice,Operator")]
        public async Task<IActionResult> GetAll()
        {
            var owners = await _service.GetAllAsync();
            return Ok(owners);
        }

        [HttpGet("{nic}")]
        public async Task<IActionResult> GetByNic(string nic)
        {
            var owner = await _service.GetByNicAsync(nic);
            return owner == null
                ? NotFound(new { message = "EV Owner not found" })
                : Ok(owner);
        }

        [HttpPut("{nic}")]
        public async Task<IActionResult> Update(string nic, [FromBody] EVOwner owner)
        {
            await _service.UpdateAsync(nic, owner);
            return Ok(new { message = "EV Owner updated successfully" });
        }

        [HttpPatch("{nic}/deactivate")]
        [Authorize(Roles = "Backoffice")]
        public async Task<IActionResult> Deactivate(string nic)
        {
            await _service.DeactivateAsync(nic);
            return Ok(new { message = "EV Owner deactivated" });
        }

        [HttpPatch("{nic}/activate")]
        [Authorize(Roles = "Backoffice")]
        public async Task<IActionResult> Activate(string nic)
        {
            await _service.ActivateAsync(nic);
            return Ok(new { message = "EV Owner activated" });
        }

        [HttpDelete("{nic}")]
        [Authorize(Roles = "Backoffice")]
        public async Task<IActionResult> Delete(string nic)
        {
            await _service.DeleteAsync(nic);
            return Ok(new { message = "EV Owner deleted successfully" });
        }
    }
}
