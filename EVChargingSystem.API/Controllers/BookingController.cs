// ============================================================================
// File: BookingController.cs
// Description: API controller for booking management and mobile app operations
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;
using EVChargingSystem.Infrastructure.Security;
using System.Security.Claims;
using EVChargingSystem.Domain.Enums;
using MongoDB.Bson;

namespace EVChargingSystem.API.Controllers
{
    /// <summary>
    /// Controller for managing bookings with mobile app support
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _service;
        /// <summary>
        /// Initializes a new instance of the BookingController class
        /// </summary>
        /// <param name="service">Booking service for booking operations</param>
        /// <param name="slotService">Slot service for slot operations</param>
        public BookingController(IBookingService service)
        {
            _service = service;
        }

        /// <summary>
        /// Creates a new booking reservation
        /// </summary>
        /// <param name="booking">Booking data</param>
        /// <returns>Success message with booking ID</returns>
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] Booking booking)
        {
            try
            {
                string? nic = null;
                // Allow BACKOFFICE_OPERATOR users to provide NIC in the request body.
                // Other authenticated users must have NIC in their token claims.
                if (User.IsInRole("BACKOFFICE_OPERATOR"))
                {
                    nic = booking.OwnerNIC;
                }
                else
                {
                    nic = User.FindFirst("NIC")?.Value;
                }
                if (string.IsNullOrEmpty(nic))
                {
                    return Unauthorized(new { message = "NIC is required (in token or request body)" });
                }

                booking.OwnerNIC = nic;

                // Ensure we have a server-generated ID before inserting so QR payloads can include it
                if (string.IsNullOrWhiteSpace(booking.Id))
                {
                    booking.Id = ObjectId.GenerateNewId().ToString();
                }

                if (!booking.IsWithin7Days)
                {
                    return BadRequest(new { message = "Reservation must be within 7 days from booking date" });
                }

                // Persist first (Id is already set above), then generate QR if needed
                await _service.CreateAsync(booking);

                if (booking.Status == StatusType.Confirmed)
                {
                    booking.QRCode = QRCodeGenerator.GenerateQRCodeForReservation(
                        booking.Id, booking.OwnerNIC, booking.StationId, booking.ReservationDate);

                    // Persist the QR update
                    await _service.UpdateAsync(booking.Id, booking);
                }

                return Ok(new { message = "Booking created successfully", bookingId = booking.Id });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        [Authorize(Roles = "BACKOFFICE_OPERATOR,STATION_OPERATOR")]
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
        [Authorize(Roles = "STATION_OPERATOR,BACKOFFICE_OPERATOR")]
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
        [Authorize]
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
        [Authorize(Roles = "STATION_OPERATOR,BACKOFFICE_OPERATOR")]
        public async Task<IActionResult> Confirm(string id)
        {
            try
            {
                // 1) Confirm booking status
                await _service.ConfirmAsync(id);

                // 2) Fetch the updated booking to access SlotId
                var booking = await _service.GetByIdAsync(id);
                if (booking == null)
                    return NotFound(new { message = "Booking not found after confirmation" });

                return Ok(new { message = "Booking confirmed successfully; slot marked unavailable" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{id}/complete")]
        [Authorize(Roles = "STATION_OPERATOR,BACKOFFICE_OPERATOR")]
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

        // Mobile-specific endpoints for EV owners
        [HttpGet("mobile")]
        [Authorize]
        public async Task<IActionResult> GetOwnerBookings()
        {
            try
            {
                // ✅ Extract NIC from token
                var nic = User.FindFirst("NIC")?.Value;

                if (string.IsNullOrWhiteSpace(nic))
                    return Unauthorized(new { message = "Invalid token: NIC claim missing." });

                // ✅ Call service layer
                var bookings = await _service.GetByOwnerNICAsync(nic);

                return Ok(bookings);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("mobile/create")]
[Authorize]
public async Task<IActionResult> CreateMobileBooking([FromBody] MobileBookingRequest request)
{
    try
    {
        var nic = User.FindFirst("NIC")?.Value;
        if (string.IsNullOrWhiteSpace(nic))
            return Unauthorized(new { message = "Invalid token: NIC claim missing." });

        if (string.IsNullOrWhiteSpace(request.StationId))
            return BadRequest(new { message = "StationId is required" });

        if (request.PhysicalSlotNumber < 1)
            return BadRequest(new { message = "PhysicalSlotNumber must be >= 1" });

        if (request.EndTime <= request.StartTime)
            return BadRequest(new { message = "EndTime must be greater than StartTime" });

        // Build domain entity
        var booking = new Booking
        {
            OwnerNIC = nic,
            StationId = request.StationId,
            PhysicalSlotNumber = request.PhysicalSlotNumber,
            ReservationDate = request.ReservationDate.ToUniversalTime().Date,
            StartTime = request.StartTime.ToUniversalTime(),
            EndTime = request.EndTime.ToUniversalTime(),
            Status = StatusType.Pending,
            Notes = request.Notes
        };

        // 7-day limit
        if (!booking.IsWithin7Days)
            return BadRequest(new { message = "Reservation must be within 7 days from now" });

        await _service.CreateAsync(booking);

        // ✅ Response — matches mobile expectation
        return Ok(new
        {
            message = "Booking created successfully",
            bookingId = booking.Id
        });
    }
    catch (Exception ex)
    {
        return BadRequest(new { message = ex.Message });
    }
}

// Helper
private static bool TryParseTime(string hhmm, out int h, out int m)
{
    h = m = 0;
    var parts = hhmm.Split(':');
    if (parts.Length != 2) return false;
    if (!int.TryParse(parts[0], out h)) return false;
    if (!int.TryParse(parts[1], out m)) return false;
    if (h is < 0 or > 23) return false;
    if (m is < 0 or > 59) return false;
    return true;
}

        [HttpPut("mobile/{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateMobileBooking(string id, [FromBody] MobileBookingRequest request)
        {
            try
            {
                var nic = User.FindFirst("NIC")?.Value;
                Console.WriteLine($"[BookingController] Token NIC claim: '{nic}'");
                if (string.IsNullOrEmpty(nic))
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                var existingBooking = await _service.GetByIdAsync(id);
                if (existingBooking == null)
                {
                    return NotFound(new { message = "Booking not found" });
                }

                if (existingBooking.OwnerNIC != nic)
                {
                    return Forbid("You can only modify your own bookings");
                }

                if (!existingBooking.CanBeModified)
                {
                    return BadRequest(new { message = "Booking cannot be modified less than 12 hours before reservation" });
                }

                existingBooking.StationId = request.StationId;
                existingBooking.ReservationDate = (DateTime)request.ReservationDate;
                existingBooking.Notes = request.Notes;

                await _service.UpdateAsync(id, existingBooking);
                return Ok(new { message = "Booking updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("mobile/{id}/cancel")]
        [Authorize]
        public async Task<IActionResult> CancelMobileBooking(string id)
        {
            try
            {
                var nic = User.FindFirst("NIC")?.Value;
                Console.WriteLine($"[BookingController] Token NIC claim: '{nic}'");
                if (string.IsNullOrEmpty(nic))
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                var existingBooking = await _service.GetByIdAsync(id);
                if (existingBooking == null)
                {
                    return NotFound(new { message = "Booking not found" });
                }

                if (existingBooking.OwnerNIC != nic)
                {
                    return Forbid("You can only cancel your own bookings");
                }

                if (!existingBooking.CanBeCancelled)
                {
                    return BadRequest(new { message = "Booking cannot be cancelled less than 12 hours before reservation" });
                }

                await _service.CancelAsync(id);
                return Ok(new { message = "Booking cancelled successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("mobile/{id}/confirm")]
        [Authorize]
        public async Task<IActionResult> ConfirmMobileBooking(string id)
        {
            try
            {
                var nic = User.FindFirst("NIC")?.Value;
                Console.WriteLine($"[BookingController] Token NIC claim: '{nic}'");
                if (string.IsNullOrEmpty(nic))
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                var existingBooking = await _service.GetByIdAsync(id);
                if (existingBooking == null)
                {
                    return NotFound(new { message = "Booking not found" });
                }

                if (existingBooking.OwnerNIC != nic)
                {
                    return Forbid("You can only confirm your own bookings");
                }

                await _service.ConfirmAsync(id);

                // Ensure we have a BookingId on the entity (defensive)
                if (string.IsNullOrWhiteSpace(existingBooking.Id))
                {
                    existingBooking.Id = id;
                }

                // Generate QR code for confirmed booking
                existingBooking.QRCode = QRCodeGenerator.GenerateQRCodeForReservation(
                    existingBooking.Id, existingBooking.OwnerNIC, existingBooking.StationId, 
                    existingBooking.ReservationDate);
                
                await _service.UpdateAsync(id, existingBooking);
                
                return Ok(new { 
                    message = "Booking confirmed successfully", 
                    qrCode = existingBooking.QRCode 
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // EV Operator QR scanning endpoint
        [HttpPost("mobile/scan-qr")]
        [Authorize]
        // [Authorize(Roles = "STATION_OPERATOR,BACKOFFICE_OPERATOR")]
        public async Task<IActionResult> ScanQRCode([FromBody] QRScanRequest request)
        {
            try
            {
                if (request is null || string.IsNullOrWhiteSpace(request.QRCode))
                    return BadRequest(new { message = "qrCode is required" });

                var raw = request.QRCode.Trim();
                string qrJson;

                if (raw.StartsWith("{")) // raw JSON string provided
                {
                    qrJson = raw;
                }
                else
                {
                    // normalize URL-safe base64 (if any)
                    raw = raw.Replace('-', '+').Replace('_', '/');
                    // pad base64
                    switch (raw.Length % 4)
                    {
                        case 2: raw += "=="; break;
                        case 3: raw += "="; break;
                    }
                    var bytes = Convert.FromBase64String(raw);
                    qrJson = System.Text.Encoding.UTF8.GetString(bytes);
                }

                var bookingData = System.Text.Json.JsonSerializer.Deserialize<QRCodeData>(qrJson);
                if (bookingData == null)
                    return BadRequest(new { message = "Invalid QR code content" });

                var booking = await _service.GetByIdAsync(bookingData.BookingId);
                if (booking == null)
                    return NotFound(new { message = "Booking not found" });

                if (booking.Status != StatusType.Confirmed)
                    return BadRequest(new { message = "Booking is not confirmed" });

                return Ok(new {
                    message = "QR code verified successfully",
                    booking,
                    bookingData
                });
            }
            catch (FormatException)
            {
                return BadRequest(new { message = "Invalid QR code format (base64)" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("mobile/{id}/finalize")]
        [Authorize(Roles = "STATION_OPERATOR,BACKOFFICE_OPERATOR")]
        public async Task<IActionResult> FinalizeBooking(string id)
        {
            try
            {
                await _service.CompleteAsync(id);
                return Ok(new { message = "Booking finalized successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public class MobileBookingRequest
    {
        public string StationId { get; set; } = string.Empty;
        public int PhysicalSlotNumber { get; set; }

        // User-selected date and time range (all in UTC)
        public DateTime ReservationDate { get; set; } // e.g., 2025-10-24T00:00:00Z (midnight of the chosen day)
        public DateTime StartTime { get; set; }       // e.g., 2025-10-24T09:00:00Z
        public DateTime EndTime { get; set; }         // e.g., 2025-10-24T10:30:00Z

        public string? Notes { get; set; }
    }

    /// <summary>
    /// Request model for QR code scanning
    /// </summary>
    public class QRScanRequest
    {
        public string QRCode { get; set; } = string.Empty;
    }

    /// <summary>
    /// Model representing QR code data for bookings
    /// </summary>
    public class QRCodeData
    {
        public string BookingId { get; set; } = string.Empty;
        public string OwnerNIC { get; set; } = string.Empty;
        public string StationId { get; set; } = string.Empty;
        public string SlotId { get; set; } = string.Empty;
        public DateTime ReservationDate { get; set; }
        public DateTime GeneratedAt { get; set; }
    }
}
