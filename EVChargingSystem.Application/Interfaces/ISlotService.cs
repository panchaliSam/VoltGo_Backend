// ============================================================================
// File: ISlotService.cs
// Description: Interface defining slot management service operations
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Interfaces
{
    /// <summary>
    /// Service interface for charging slot management operations
    /// </summary>
    public interface ISlotService
    {
        /// <summary>
        /// Gets a slot by its unique identifier
        /// </summary>
        /// <param name="id">Slot ID</param>
        /// <returns>Slot object if found, null otherwise</returns>
        Task<Slot?> GetByIdAsync(string id);
        
        /// <summary>
        /// Retrieves all slots from the system
        /// </summary>
        /// <returns>Collection of all slots</returns>
        Task<IEnumerable<Slot>> GetAllAsync();
        
        /// <summary>
        /// Gets all slots for a specific charging station
        /// </summary>
        /// <param name="stationId">Station ID</param>
        /// <returns>Collection of slots for the specified station</returns>
        Task<IEnumerable<Slot>> GetByStationIdAsync(string stationId);
        
        /// <summary>
        /// Gets available slots for a station within a time range
        /// </summary>
        /// <param name="stationId">Station ID</param>
        /// <param name="startTime">Start time of the range</param>
        /// <param name="endTime">End time of the range</param>
        /// <returns>Collection of available slots</returns>
        Task<IEnumerable<Slot>> GetAvailableSlotsAsync(string stationId, DateTime startTime, DateTime endTime);
        
        /// <summary>
        /// Creates a new slot
        /// </summary>
        /// <param name="slot">Slot object to create</param>
        /// <returns>Created slot object</returns>
        Task<Slot?> CreateAsync(Slot slot);
        
        /// <summary>
        /// Updates an existing slot
        /// </summary>
        /// <param name="id">Slot ID</param>
        /// <param name="slot">Updated slot object</param>
        /// <returns>Updated slot object</returns>
        Task<Slot?> UpdateAsync(string id, Slot slot);
        
        /// <summary>
        /// Deletes a slot from the system
        /// </summary>
        /// <param name="id">Slot ID</param>
        /// <returns>True if deletion successful, false otherwise</returns>
        Task<bool> DeleteAsync(string id);

        Task SetAvailabilityAsync(string bookingSlotId, bool b);
    }
}

