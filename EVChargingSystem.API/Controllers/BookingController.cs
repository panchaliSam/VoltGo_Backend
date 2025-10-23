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
        private readonly ISlotService _slotService;

        /// <summary>
        /// Initializes a new instance of the BookingController class
        /// </summary>
        /// <param name="service">Booking service for booking operations</param>
        /// <param name="slotService">Slot service for slot operations</param>
        public BookingController(IBookingService service, ISlotService slotService)
        {
            _service = service;
            _slotService = slotService;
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

                if (booking.Status == "Confirmed")
                {
                    booking.QRCode = QRCodeGenerator.GenerateQRCodeForReservation(
                        booking.Id, booking.OwnerNIC, booking.StationId, booking.SlotId, booking.ReservationDate);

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

                // 3) Mark the relevant slot as NOT available
                if (!string.IsNullOrWhiteSpace(booking.SlotId))
                {
                    // NOTE: Ensure ISlotService exposes this method in your application layer.
                    await _slotService.SetAvailabilityAsync(booking.SlotId, false);
                }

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
                Console.WriteLine($"[BookingController] Token NIC claim: '{nic}'");
                if (string.IsNullOrEmpty(nic))
                {
                    return Unauthorized(new { message = "Invalid token" });
                }

                var booking = new Booking
                {
                    OwnerNIC = nic,
                    StationId = request.StationId,
                    SlotId = request.SlotId,
                    ReservationDate = request.ReservationDate,
                    Status = "Pending",
                    Notes = request.Notes
                };

                // Validate 7-day limit
                if (!booking.IsWithin7Days)
                {
                    return BadRequest(new { message = "Reservation must be within 7 days from booking date" });
                }

                await _service.CreateAsync(booking);
                return Ok(new { message = "Booking created successfully", bookingId = booking.Id });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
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
                existingBooking.SlotId = request.SlotId;
                existingBooking.ReservationDate = request.ReservationDate;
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
                    existingBooking.SlotId, existingBooking.ReservationDate);
                
                await _service.UpdateAsync(id, existingBooking);

                // Also mark the chosen slot as NOT available after confirmation
                if (!string.IsNullOrWhiteSpace(existingBooking.SlotId))
                {
                    // NOTE: Ensure ISlotService exposes this method in your application layer.
                    await _slotService.SetAvailabilityAsync(existingBooking.SlotId, false);
                }
                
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

                if (booking.Status != "Confirmed")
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

    /// <summary>
    /// Request model for mobile booking creation
    /// </summary>
    public class MobileBookingRequest
    {
        public string StationId { get; set; } = string.Empty;
        public string SlotId { get; set; } = string.Empty;
        public DateTime ReservationDate { get; set; }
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
