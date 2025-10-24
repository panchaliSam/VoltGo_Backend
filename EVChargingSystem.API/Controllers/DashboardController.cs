// ============================================================================
// File: DashboardController.cs
// Description: API controller for dashboard statistics and analytics
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EVChargingSystem.Application.Interfaces;
using System.Security.Claims;
using EVChargingSystem.Domain.Enums;

namespace EVChargingSystem.API.Controllers
{
    /// <summary>
    /// Controller for dashboard statistics for EV owners and operators
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly IStationService _stationService;
        private readonly IUserService _userService;

        /// <summary>
        /// Initializes a new instance of the DashboardController class
        /// </summary>
        /// <param name="bookingService">Booking service for booking data</param>
        /// <param name="stationService">Station service for station data</param>
        /// <param name="userService">User service for user data</param>
        public DashboardController(IBookingService bookingService, IStationService stationService, IUserService userService)
        {
            _bookingService = bookingService;
            _stationService = stationService;
            _userService = userService;
        }

        /// <summary>
        /// Retrieves dashboard statistics for EV owners
        /// </summary>
        /// <returns>EV owner statistics including bookings</returns>
        [HttpGet("ev-owner/stats")]
        [Authorize(Roles = "EV_OWNER")]
        public async Task<IActionResult> GetEVOwnerStats()
        {
            try
            {
                var userId = User.FindFirst("UserId")?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                var user = await _userService.GetByIdAsync(userId);
                if (user == null || user.Role != RoleType.EV_OWNER || string.IsNullOrEmpty(user.NIC))
                {
                    return Unauthorized(new { message = "EV Owner not found" });
                }

                var bookings = await _bookingService.GetByOwnerNICAsync(user.NIC);
                var now = DateTime.UtcNow;

                var stats = new
                {
                    PendingReservations = bookings.Count(b => b.Status == StatusType.Pending && b.ReservationDate > now),
                    ApprovedReservations = bookings.Count(b => b.Status == StatusType.Confirmed && b.ReservationDate > now),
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

        /// <summary>
        /// Retrieves nearby active charging stations
        /// </summary>
        /// <param name="latitude">User's latitude coordinate</param>
        /// <param name="longitude">User's longitude coordinate</param>
        /// <param name="radius">Search radius in kilometers</param>
        /// <returns>List of nearby active stations</returns>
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
                    // For now, return all active stations since we don't have coordinates in the entity
                    // In a real implementation, you would add latitude/longitude to the ChargingStation entity
                    activeStations = activeStations.ToList();
                }

                return Ok(activeStations);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves dashboard statistics for operators and back office
        /// </summary>
        /// <returns>Operator statistics including stations and bookings</returns>
        [HttpGet("operator/stats")]
        [Authorize(Roles = "BACKOFFICE_OPERATOR,STATION_OPERATOR")]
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
                    PendingBookings = bookings.Count(b => b.Status == StatusType.Pending),
                    ConfirmedBookings = bookings.Count(b => b.Status == StatusType.Confirmed),
                    TodayBookings = bookings.Count(b => b.ReservationDate.Date == now.Date)
                };

                return Ok(stats);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Calculates the distance between two geographic coordinates using Haversine formula
        /// </summary>
        /// <param name="lat1">Latitude of first point</param>
        /// <param name="lon1">Longitude of first point</param>
        /// <param name="lat2">Latitude of second point</param>
        /// <param name="lon2">Longitude of second point</param>
        /// <returns>Distance in kilometers</returns>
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

        /// <summary>
        /// Converts degrees to radians
        /// </summary>
        /// <param name="degrees">Angle in degrees</param>
        /// <returns>Angle in radians</returns>
        private double ToRadians(double degrees)
        {
            return degrees * (Math.PI / 180);
        }
    }
}

