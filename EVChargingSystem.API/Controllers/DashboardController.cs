using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EVChargingSystem.Application.Interfaces;
using System.Security.Claims;

namespace EVChargingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly IStationService _stationService;

        public DashboardController(IBookingService bookingService, IStationService stationService)
        {
            _bookingService = bookingService;
            _stationService = stationService;
        }

        [HttpGet("ev-owner/stats")]
        public async Task<IActionResult> GetEVOwnerStats()
        {
            try
            {
                var nic = User.FindFirst(ClaimTypes.Name)?.Value;
                if (string.IsNullOrEmpty(nic))
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                var bookings = await _bookingService.GetByOwnerNICAsync(nic);
                var now = DateTime.UtcNow;

                var stats = new
                {
                    PendingReservations = bookings.Count(b => b.Status == "Pending" && b.ReservationDate > now),
                    ApprovedReservations = bookings.Count(b => b.Status == "Confirmed" && b.ReservationDate > now),
                    TotalBookings = bookings.Count(),
                    RecentBookings = bookings.OrderByDescending(b => b.CreatedAt).Take(5)
                };

                return Ok(stats);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("stations/nearby")]
        public async Task<IActionResult> GetNearbyStations([FromQuery] double? latitude, [FromQuery] double? longitude, [FromQuery] double radius = 10.0)
        {
            try
            {
                var stations = await _stationService.GetAllAsync();
                var activeStations = stations.Where(s => s.IsActive).ToList();

                // If coordinates provided, filter by distance (simplified calculation)
                if (latitude.HasValue && longitude.HasValue)
                {
                    activeStations = activeStations.Where(s => 
                        s.Latitude.HasValue && s.Longitude.HasValue &&
                        CalculateDistance(latitude.Value, longitude.Value, s.Latitude.Value, s.Longitude.Value) <= radius
                    ).ToList();
                }

                return Ok(activeStations);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("operator/stats")]
        [Authorize(Roles = "Backoffice,Operator")]
        public async Task<IActionResult> GetOperatorStats()
        {
            try
            {
                var bookings = await _bookingService.GetAllAsync();
                var stations = await _stationService.GetAllAsync();
                var now = DateTime.UtcNow;

                var stats = new
                {
                    TotalStations = stations.Count(),
                    ActiveStations = stations.Count(s => s.IsActive),
                    TotalBookings = bookings.Count(),
                    PendingBookings = bookings.Count(b => b.Status == "Pending"),
                    ConfirmedBookings = bookings.Count(b => b.Status == "Confirmed"),
                    TodayBookings = bookings.Count(b => b.ReservationDate.Date == now.Date)
                };

                return Ok(stats);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371; // Earth's radius in kilometers
            var dLat = ToRadians(lat2 - lat1);
            var dLon = ToRadians(lon2 - lon1);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        private double ToRadians(double degrees)
        {
            return degrees * (Math.PI / 180);
        }
    }
}
