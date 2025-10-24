// ============================================================================
// File: BookingService.cs
// Description: Service implementation for booking management operations
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;
using System.Text.Json;
using EVChargingSystem.Domain.Enums;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;

namespace EVChargingSystem.Application.Services
{
    /// <summary>
    /// Service implementation for managing charging station bookings
    /// </summary>
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _repo;
        private readonly IStationRepository _stationRepo;
        private readonly IUserRepository _ownerRepo;
        private readonly ILogger<BookingService> _logger;

        /// <summary>
        /// Initializes a new instance of the BookingService class
        /// </summary>
        /// <param name="repo">Booking repository for data access</param>
        /// <param name="stationRepo">Station repository for validation checks</param>
        /// <param name="ownerRepo">User repository for EV owner validation</param>
        /// <param name="logger">Logger instance for logging</param>
        public BookingService(IBookingRepository repo, IStationRepository stationRepo, IUserRepository ownerRepo, ILogger<BookingService> logger)
        {
            _repo = repo;
            _stationRepo = stationRepo;
            _ownerRepo = ownerRepo;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves all bookings from the system
        /// </summary>
        /// <returns>Collection of all bookings</returns>
        public async Task<IEnumerable<Booking>> GetAllAsync() => await _repo.GetAllAsync();

        /// <summary>
        /// Gets a booking by its unique identifier
        /// </summary>
        /// <param name="id">Booking ID</param>
        /// <returns>Booking object if found, null otherwise</returns>
        public async Task<Booking?> GetByIdAsync(string id) => await _repo.GetByIdAsync(id);

        /// <summary>
        /// Gets all bookings for a specific EV owner by their NIC
        /// </summary>
        /// <param name="nic">Owner's National Identity Card number</param>
        /// <returns>Collection of bookings for the specified owner</returns>
        public async Task<IEnumerable<Booking>> GetByOwnerNICAsync(string nic) => 
            await _repo.GetByOwnerNICAsync(nic);

        /// <summary>
        /// Gets all bookings for a specific charging station
        /// </summary>
        /// <param name="stationId">Station ID</param>
        /// <returns>Collection of bookings for the specified station</returns>
        public async Task<IEnumerable<Booking>> GetByStationIdAsync(string stationId) => 
            await _repo.GetByStationIdAsync(stationId);

        /// <summary>
        /// Creates a new booking with comprehensive validation and QR code generation
        /// </summary>
        /// <param name="booking">Booking object to create</param>
        /// <exception cref="InvalidOperationException">Thrown when validation fails</exception>
        public async Task CreateAsync(Booking booking)
        {
            // Validate reservation date (within 7 days)
            if ((booking.ReservationDate - DateTime.UtcNow).TotalDays > 7)
                throw new InvalidOperationException("Reservations allowed only within 7 days.");

            // Validate that the station exists and is active
            var station = await _stationRepo.GetByIdAsync(booking.StationId);
            if (station == null || !station.IsActive)
                throw new InvalidOperationException("Station not found or inactive.");

            // Validate that the owner exists and is active
            var owner = await _ownerRepo.GetByNICAsync(booking.OwnerNIC);
            _logger.LogInformation("Owner lookup for NIC {NIC}: Found={Found}", booking.OwnerNIC, owner != null);
            if (owner == null)
                throw new InvalidOperationException("EV Owner not found.");
            
            _logger.LogInformation("Owner {NIC} IsActive={IsActive}", booking.OwnerNIC, owner.IsActive);

            if (!owner.IsActive)
                throw new InvalidOperationException("EV Owner is inactive.");
            booking.StartTime = booking.StartTime.ToUniversalTime();
            booking.EndTime   = booking.EndTime.ToUniversalTime();

            if (booking.EndTime <= booking.StartTime)
                throw new InvalidOperationException("EndTime must be greater than StartTime.");

            // 🔒 Overlap check for same station + slot
            var overlap = await _repo.HasOverlapAsync(
                booking.StationId,
                booking.PhysicalSlotNumber,
                booking.StartTime,
                booking.EndTime);

            if (overlap)
                throw new InvalidOperationException("Selected time overlaps an existing reservation for this slot.");

            // Check if station has available slots
            var existingBookings = await _repo.GetByStationIdAsync(booking.StationId);
            var bookingsOnDate = existingBookings.Count(b => 
                b.ReservationDate.Date == booking.ReservationDate.Date && 
                b.Status != StatusType.Cancelled);

            if (bookingsOnDate >= station.AvailableSlots)
                throw new InvalidOperationException("No available slots for the selected date.");

            // Ensure we have an Id before generating a QR or persisting
            if (string.IsNullOrWhiteSpace(booking.Id))
            {
                booking.Id = ObjectId.GenerateNewId().ToString();
            }

            // Generate QR code
            booking.QRCode = GenerateQRCode(booking);

            await _repo.CreateAsync(booking);
        }

        /// <summary>
        /// Updates an existing booking with time constraints validation
        /// </summary>
        /// <param name="id">Booking ID</param>
        /// <param name="booking">Updated booking object</param>
        /// <exception cref="KeyNotFoundException">Thrown when booking is not found</exception>
        /// <exception cref="InvalidOperationException">Thrown when update time constraint violated</exception>
        public async Task UpdateAsync(string id, Booking booking)
        {
            var existingBooking = await _repo.GetByIdAsync(id);
            if (existingBooking == null) throw new KeyNotFoundException("Booking not found");
            
            if ((booking.ReservationDate - DateTime.UtcNow).TotalHours < 12)
                throw new InvalidOperationException("Update must be at least 12 hours before reservation.");
            
            // Preserve the same Id and regenerate QR to reflect any changed fields
            booking.Id = id;
            booking.StartTime = booking.StartTime.ToUniversalTime();
            booking.EndTime   = booking.EndTime.ToUniversalTime();

            if (booking.EndTime <= booking.StartTime)
                throw new InvalidOperationException("EndTime must be greater than StartTime.");

            // 🔒 Overlap check excluding self
            var overlap = await _repo.HasOverlapAsync(
                booking.StationId,
                booking.PhysicalSlotNumber,
                booking.StartTime,
                booking.EndTime,
                excludeBookingId: id);

            if (overlap)
                throw new InvalidOperationException("Selected time overlaps an existing reservation for this slot.");

            // keep your 12-hour rule, QR regen, etc.
            if ((booking.ReservationDate - DateTime.UtcNow).TotalHours < 12)
                throw new InvalidOperationException("Update must be at least 12 hours before reservation.");
            booking.QRCode = GenerateQRCode(booking);
            await _repo.UpdateAsync(id, booking);
        }

        /// <summary>
        /// Cancels a booking with time constraints validation
        /// </summary>
        /// <param name="id">Booking ID</param>
        /// <exception cref="KeyNotFoundException">Thrown when booking is not found</exception>
        /// <exception cref="InvalidOperationException">Thrown when cancellation time constraint violated</exception>
        public async Task CancelAsync(string id)
        {
            var booking = await _repo.GetByIdAsync(id);
            if (booking == null) throw new KeyNotFoundException("Booking not found");

            if ((booking.ReservationDate - DateTime.UtcNow).TotalHours < 12)
                throw new InvalidOperationException("Cancel must be at least 12 hours before reservation.");

            booking.Status = StatusType.Cancelled;
            await _repo.UpdateAsync(id, booking);
        }

        /// <summary>
        /// Confirms a booking and records the confirmation timestamp
        /// </summary>
        /// <param name="id">Booking ID</param>
        /// <exception cref="KeyNotFoundException">Thrown when booking is not found</exception>
        public async Task ConfirmAsync(string id)
        {
            var booking = await _repo.GetByIdAsync(id);
            if (booking == null) throw new KeyNotFoundException("Booking not found");

            booking.Status = StatusType.Confirmed;
            booking.ConfirmedAt = DateTime.UtcNow;
            booking.QRCode = GenerateQRCode(booking);
            await _repo.UpdateAsync(id, booking);
        }

        /// <summary>
        /// Marks a booking as completed and records the completion timestamp
        /// </summary>
        /// <param name="id">Booking ID</param>
        /// <exception cref="KeyNotFoundException">Thrown when booking is not found</exception>
        public async Task CompleteAsync(string id)
        {
            var booking = await _repo.GetByIdAsync(id);
            if (booking == null) throw new KeyNotFoundException("Booking not found");

            booking.Status = StatusType.Completed;
            booking.CompletedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(id, booking);
        }

        /// <summary>
        /// Generates a QR code for a booking containing essential booking information
        /// </summary>
        /// <param name="booking">Booking object to generate QR code for</param>
        /// <returns>JSON serialized string containing booking data</returns>
        private string GenerateQRCode(Booking booking)
        {
            var qrData = new
            {
                BookingId = booking.Id,
                OwnerNIC = booking.OwnerNIC,
                StationId = booking.StationId,
                ReservationDate = booking.ReservationDate,
                Status = booking.Status
            };
            return JsonSerializer.Serialize(qrData);
        }
    }
}
