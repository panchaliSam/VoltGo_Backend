// ============================================================================
// File: IBookingService.cs
// Description: Interface defining booking management service operations
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Interfaces
{
    /// <summary>
    /// Service interface for booking management operations
    /// </summary>
    public interface IBookingService
    {
        /// <summary>
        /// Retrieves all bookings from the system
        /// </summary>
        /// <returns>Collection of all bookings</returns>
        Task<IEnumerable<Booking>> GetAllAsync();
        
        /// <summary>
        /// Gets a booking by its unique identifier
        /// </summary>
        /// <param name="id">Booking ID</param>
        /// <returns>Booking object if found, null otherwise</returns>
        Task<Booking?> GetByIdAsync(string id);
        
        /// <summary>
        /// Gets all bookings for a specific EV owner by their NIC
        /// </summary>
        /// <param name="nic">Owner's National Identity Card number</param>
        /// <returns>Collection of bookings for the specified owner</returns>
        Task<IEnumerable<Booking>> GetByOwnerNICAsync(string nic);
        
        /// <summary>
        /// Gets all bookings for a specific charging station
        /// </summary>
        /// <param name="stationId">Station ID</param>
        /// <returns>Collection of bookings for the specified station</returns>
        Task<IEnumerable<Booking>> GetByStationIdAsync(string stationId);
        
        /// <summary>
        /// Creates a new booking
        /// </summary>
        /// <param name="booking">Booking object to create</param>
        Task CreateAsync(Booking booking);
        
        /// <summary>
        /// Updates an existing booking
        /// </summary>
        /// <param name="id">Booking ID</param>
        /// <param name="booking">Updated booking object</param>
        Task UpdateAsync(string id, Booking booking);
        
        /// <summary>
        /// Cancels a booking
        /// </summary>
        /// <param name="id">Booking ID</param>
        Task CancelAsync(string id);
        
        /// <summary>
        /// Confirms a booking
        /// </summary>
        /// <param name="id">Booking ID</param>
        Task ConfirmAsync(string id);
        
        /// <summary>
        /// Marks a booking as completed
        /// </summary>
        /// <param name="id">Booking ID</param>
        Task CompleteAsync(string id);
    }
}
