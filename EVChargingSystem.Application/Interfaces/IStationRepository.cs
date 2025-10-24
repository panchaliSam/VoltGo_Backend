// ============================================================================
// File: IStationRepository.cs
// Description: Repository interface for charging station data access operations
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using EVChargingSystem.Application.DTOs;
using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Interfaces
{
    /// <summary>
    /// Repository interface for charging station data persistence operations
    /// </summary>
    public interface IStationRepository
    {
        /// <summary>
        /// Retrieves a charging station by its unique identifier
        /// </summary>
        /// <param name="id">Station ID</param>
        /// <returns>ChargingStation object if found, null otherwise</returns>
        Task<ChargingStation?> GetByIdAsync(string id);
        
        /// <summary>
        /// Retrieves all charging stations from the database
        /// </summary>
        /// <returns>Collection of all charging stations</returns>
        Task<IEnumerable<ChargingStation>> GetAllAsync();
        
        /// <summary>
        /// Creates a new charging station in the database
        /// </summary>
        /// <param name="station">ChargingStation object to create</param>
        Task CreateAsync(ChargingStation station);
        
        /// <summary>
        /// Updates an existing charging station in the database
        /// </summary>
        /// <param name="id">Station ID</param>
        /// <param name="station">Updated ChargingStation object</param>
        Task UpdateAsync(string id, ChargingStation station);
        
        /// <summary>
        /// Deletes a charging station from the database
        /// </summary>
        /// <param name="id">Station ID</param>
        Task DeleteAsync(string id);
        
        
        Task UpdateDetailsAsync(string id, StationDto.StationDetailsUpdateDto dto);

        Task UpsertScheduleAsync(string id, StationDto.StationScheduleUpsertDto dto);

        Task UpsertCapacityAsync(string id, StationDto.StationCapacityUpsertDto dto);

        Task BlockSlotAsync(string id, StationDto.SlotBlockRequest request);
    }
}
