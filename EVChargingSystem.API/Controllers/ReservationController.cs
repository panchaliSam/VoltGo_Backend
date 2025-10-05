using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReservationController : ControllerBase
    {
        private readonly IReservationService _reservationService;

        public ReservationController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        [HttpGet]
        [Authorize(Roles = "BackOffice")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var reservations = await _reservationService.GetAllAsync();
                return Ok(reservations);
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
                var reservation = await _reservationService.GetByIdAsync(id);
                if (reservation == null)
                    return NotFound(new { message = "Reservation not found" });

                return Ok(reservation);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("owner/{ownerNIC}")]
        public async Task<IActionResult> GetByOwnerNIC(string ownerNIC)
        {
            try
            {
                var reservations = await _reservationService.GetByOwnerNICAsync(ownerNIC);
                return Ok(reservations);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("station/{stationId}")]
        [Authorize(Roles = "BackOffice,StationOperator")]
        public async Task<IActionResult> GetByStationId(string stationId)
        {
            try
            {
                var reservations = await _reservationService.GetByStationIdAsync(stationId);
                return Ok(reservations);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Reservation reservation)
        {
            try
            {
                var createdReservation = await _reservationService.CreateAsync(reservation);
                if (createdReservation == null)
                    return BadRequest(new { message = "Failed to create reservation" });

                return CreatedAtAction(nameof(GetById), new { id = createdReservation.Id }, createdReservation);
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
        public async Task<IActionResult> Update(string id, [FromBody] Reservation reservation)
        {
            try
            {
                var updatedReservation = await _reservationService.UpdateAsync(id, reservation);
                if (updatedReservation == null)
                    return NotFound(new { message = "Reservation not found" });

                return Ok(updatedReservation);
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
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                var result = await _reservationService.DeleteAsync(id);
                if (!result)
                    return NotFound(new { message = "Reservation not found" });

                return Ok(new { message = "Reservation deleted successfully" });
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

        [HttpPatch("{id}/approve")]
        [Authorize(Roles = "BackOffice,StationOperator")]
        public async Task<IActionResult> Approve(string id)
        {
            try
            {
                var result = await _reservationService.ApproveAsync(id);
                if (!result)
                    return NotFound(new { message = "Reservation not found" });

                return Ok(new { message = "Reservation approved successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{id}/cancel")]
        public async Task<IActionResult> Cancel(string id)
        {
            try
            {
                var result = await _reservationService.CancelAsync(id);
                if (!result)
                    return NotFound(new { message = "Reservation not found" });

                return Ok(new { message = "Reservation canceled successfully" });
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

        [HttpPatch("{id}/complete")]
        [Authorize(Roles = "StationOperator")]
        public async Task<IActionResult> Complete(string id)
        {
            try
            {
                var result = await _reservationService.CompleteAsync(id);
                if (!result)
                    return NotFound(new { message = "Reservation not found" });

                return Ok(new { message = "Reservation completed successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}

