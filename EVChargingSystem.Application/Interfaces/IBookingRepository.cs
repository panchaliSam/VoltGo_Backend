// ============================================================================
// File: IBookingRepository.cs
// Description: Repository interface for booking data access operations
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Interfaces
{
    /// <summary>
    /// Repository interface for booking data persistence operations
    /// </summary>
    public interface IBookingRepository
    {
        /// <summary>
        /// Retrieves a booking by its unique identifier
        /// </summary>
        /// <param name="id">Booking ID</param>
        /// <returns>Booking object if found, null otherwise</returns>
        Task<Booking?> GetByIdAsync(string id);
        
        /// <summary>
        /// Retrieves all bookings from the database
        /// </summary>
        /// <returns>Collection of all bookings</returns>
        Task<IEnumerable<Booking>> GetAllAsync();
        
        /// <summary>
        /// Retrieves all bookings for a specific EV owner
        /// </summary>
        /// <param name="nic">Owner's National Identity Card number</param>
        /// <returns>Collection of bookings for the specified owner</returns>
        Task<IEnumerable<Booking>> GetByOwnerNICAsync(string nic);
        
        /// <summary>
        /// Retrieves all bookings for a specific charging station
        /// </summary>
        /// <param name="stationId">Station ID</param>
        /// <returns>Collection of bookings for the specified station</returns>
        Task<IEnumerable<Booking>> GetByStationIdAsync(string stationId);
        
        /// <summary>
        /// Creates a new booking in the database
        /// </summary>
        /// <param name="booking">Booking object to create</param>
        Task CreateAsync(Booking booking);
        
        /// <summary>
        /// Updates an existing booking in the database
        /// </summary>
        /// <param name="id">Booking ID</param>
        /// <param name="booking">Updated booking object</param>
        Task UpdateAsync(string id, Booking booking);
        
        /// <summary>
        /// Deletes a booking from the database
        /// </summary>
        /// <param name="id">Booking ID</param>
        Task DeleteAsync(string id);
        
        Task<bool> HasOverlapAsync(
            string stationId,
            int physicalSlotNumber,
            DateTime startUtc,
            DateTime endUtc,
            string? excludeBookingId = null);
    }
}


