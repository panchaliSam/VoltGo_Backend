// ============================================================================
// File: StationService.cs
// Description: Service implementation for charging station management operations
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using EVChargingSystem.Application.DTOs;
using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Services
{
    /// <summary>
    /// Service implementation for managing charging stations
    /// </summary>
    public class StationService : IStationService
    {
        private readonly IStationRepository _repo;
        private readonly IBookingRepository _bookingRepo;

        /// <summary>
        /// Initializes a new instance of the StationService class
        /// </summary>
        /// <param name="repo">Station repository for data access</param>
        /// <param name="bookingRepo">Booking repository for validation checks</param>
        public StationService(IStationRepository repo, IBookingRepository bookingRepo)
        {
            _repo = repo;
            _bookingRepo = bookingRepo;
        }

        /// <summary>
        /// Retrieves all charging stations
        /// </summary>
        /// <returns>Collection of all charging stations</returns>
        public async Task<IEnumerable<ChargingStation>> GetAllAsync() => await _repo.GetAllAsync();

        /// <summary>
        /// Gets a charging station by its unique identifier
        /// </summary>
        /// <param name="id">Station ID</param>
        /// <returns>ChargingStation object if found, null otherwise</returns>
        public async Task<ChargingStation?> GetByIdAsync(string id) => await _repo.GetByIdAsync(id);

        /// <summary>
        /// Creates a new charging station
        /// </summary>
        /// <param name="station">ChargingStation object to create</param>
        public async Task CreateAsync(ChargingStation station) => await _repo.CreateAsync(station);

        /// <summary>
        /// Updates an existing charging station
        /// </summary>
        /// <param name="id">Station ID</param>
        /// <param name="station">Updated ChargingStation object</param>
        public async Task UpdateAsync(string id, ChargingStation station) => await _repo.UpdateAsync(id, station);

        /// <summary>
        /// Deletes a charging station from the system
        /// </summary>
        /// <param name="id">Station ID</param>
        public async Task DeleteAsync(string id) => await _repo.DeleteAsync(id);

        /// <summary>
        /// Deactivates a charging station after validating no active bookings exist
        /// </summary>
        /// <param name="id">Station ID</param>
        /// <exception cref="InvalidOperationException">Thrown when station has active future bookings</exception>
        /// <exception cref="KeyNotFoundException">Thrown when station is not found</exception>
        public async Task DeactivateAsync(string id)
        {
            var activeBookings = await _bookingRepo.GetAllAsync();
            if (activeBookings.Any(b => b.StationId == id && b.ReservationDate > DateTime.UtcNow))
                throw new InvalidOperationException("Cannot deactivate station with active bookings.");

            var station = await _repo.GetByIdAsync(id);
            if (station == null) throw new KeyNotFoundException("Station not found");

            station.IsActive = false;
            await _repo.UpdateAsync(id, station);
        }
        
        public async Task UpdateDetailsAsync(string id, StationDto.StationDetailsUpdateDto dto)
    {
        var station = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException("Station not found");
        var totalSlots = station.PhysicalSlots?.Count ?? 0;

        if (dto.AvailableSlots.HasValue)
        {
            if (dto.AvailableSlots.Value < 0)
                throw new InvalidOperationException("AvailableSlots must be >= 0");

            if (totalSlots > 0 && dto.AvailableSlots.Value > totalSlots)
                throw new InvalidOperationException("AvailableSlots cannot exceed PhysicalSlots");
        }

        await _repo.UpdateDetailsAsync(id, dto);
    }

    public async Task UpsertScheduleAsync(string id, StationDto.StationScheduleUpsertDto dto)
    {
        // Optional: validate HH:mm and that close > open; validate date strings.
        await _repo.UpsertScheduleAsync(id, dto);
    }

    public async Task UpsertCapacityAsync(string id, StationDto.StationCapacityUpsertDto dto)
    {
        if (dto.Overrides is { Count: > 0 })
        {
            var station = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException("Station not found");
            var totalSlots = station.PhysicalSlots?.Count ?? 0;
            foreach (var ov in dto.Overrides)
            {
                if (ov.AvailableSlots < 0)
                    throw new InvalidOperationException("Per-date AvailableSlots must be >= 0");
                if (totalSlots > 0 && ov.AvailableSlots > totalSlots)
                    throw new InvalidOperationException("Per-date AvailableSlots cannot exceed PhysicalSlots");
            }
        }
        await _repo.UpsertCapacityAsync(id, dto);
    }

    public async Task BlockSlotAsync(string id, StationDto.SlotBlockRequest request)
    {
        var station = await _repo.GetByIdAsync(id) ?? throw new KeyNotFoundException("Station not found");
        var totalSlots = station.PhysicalSlots?.Count ?? 0;

        if (request.PhysicalSlotNumber < 1 || (totalSlots > 0 && request.PhysicalSlotNumber > totalSlots))
            throw new InvalidOperationException("Invalid PhysicalSlotNumber");

        if (request.EndTimeUtc <= request.StartTimeUtc)
            throw new InvalidOperationException("EndTimeUtc must be greater than StartTimeUtc");

        // Optional: prevent blocking if booking already exists in that window for that slot
        var bookings = await _bookingRepo.GetByStationIdAsync(id);
        var conflict = bookings.Any(b =>
            b.PhysicalSlotNumber == request.PhysicalSlotNumber &&
            b.Status != EVChargingSystem.Domain.Enums.StatusType.Cancelled &&
            b.EndTime > request.StartTimeUtc &&
            b.StartTime < request.EndTimeUtc);

        if (conflict && request.Block)
            throw new InvalidOperationException("Cannot block: existing bookings overlap the requested window.");

        await _repo.BlockSlotAsync(id, request);
    }
    }
}
