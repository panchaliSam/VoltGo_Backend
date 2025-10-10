// ============================================================================
// File: StationService.cs
// Description: Service implementation for charging station management operations
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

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
    }
}

