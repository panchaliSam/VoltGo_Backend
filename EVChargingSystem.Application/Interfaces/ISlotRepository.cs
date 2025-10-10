// ============================================================================
// File: ISlotRepository.cs
// Description: Repository interface for slot data access operations
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Interfaces
{
    /// <summary>
    /// Repository interface for slot data persistence operations
    /// </summary>
    public interface ISlotRepository
    {
        /// <summary>
        /// Retrieves a slot by its unique identifier
        /// </summary>
        /// <param name="id">Slot ID</param>
        /// <returns>Slot object if found, null otherwise</returns>
        Task<Slot?> GetByIdAsync(string id);
        
        /// <summary>
        /// Retrieves all slots from the database
        /// </summary>
        /// <returns>Collection of all slots</returns>
        Task<IEnumerable<Slot>> GetAllAsync();
        
        /// <summary>
        /// Retrieves all slots for a specific charging station
        /// </summary>
        /// <param name="stationId">Station ID</param>
        /// <returns>Collection of slots for the specified station</returns>
        Task<IEnumerable<Slot>> GetByStationIdAsync(string stationId);
        
        /// <summary>
        /// Retrieves available slots for a station within a time range
        /// </summary>
        /// <param name="stationId">Station ID</param>
        /// <param name="startTime">Start time of the range</param>
        /// <param name="endTime">End time of the range</param>
        /// <returns>Collection of available slots</returns>
        Task<IEnumerable<Slot>> GetAvailableSlotsAsync(string stationId, DateTime startTime, DateTime endTime);
        
        /// <summary>
        /// Creates a new slot in the database
        /// </summary>
        /// <param name="slot">Slot object to create</param>
        /// <returns>Created slot object</returns>
        Task<Slot?> CreateAsync(Slot slot);
        
        /// <summary>
        /// Updates an existing slot in the database
        /// </summary>
        /// <param name="id">Slot ID</param>
        /// <param name="slot">Updated slot object</param>
        /// <returns>Updated slot object</returns>
        Task<Slot?> UpdateAsync(string id, Slot slot);
        
        /// <summary>
        /// Deletes a slot from the database
        /// </summary>
        /// <param name="id">Slot ID</param>
        /// <returns>True if deletion successful, false otherwise</returns>
        Task<bool> DeleteAsync(string id);
    }
}

