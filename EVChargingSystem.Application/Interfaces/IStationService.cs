// ============================================================================
// File: IStationService.cs
// Description: Interface defining charging station management service operations
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EVChargingSystem.Application.DTOs;
using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Interfaces
{
    /// <summary>
    /// Service interface for charging station management operations
    /// </summary>
    public interface IStationService
    {
        /// <summary>
        /// Retrieves all charging stations
        /// </summary>
        /// <returns>Collection of all charging stations</returns>
        Task<IEnumerable<ChargingStation>> GetAllAsync();
        
        /// <summary>
        /// Gets a charging station by its unique identifier
        /// </summary>
        /// <param name="id">Station ID</param>
        /// <returns>ChargingStation object if found, null otherwise</returns>
        Task<ChargingStation?> GetByIdAsync(string id);
        
        /// <summary>
        /// Creates a new charging station
        /// </summary>
        /// <param name="station">ChargingStation object to create</param>
        Task CreateAsync(ChargingStation station);
        
        /// <summary>
        /// Updates an existing charging station
        /// </summary>
        /// <param name="id">Station ID</param>
        /// <param name="station">Updated ChargingStation object</param>
        Task UpdateAsync(string id, ChargingStation station);
        
        /// <summary>
        /// Deletes a charging station from the system
        /// </summary>
        /// <param name="id">Station ID</param>
        Task DeleteAsync(string id);
        
        /// <summary>
        /// Deactivates a charging station
        /// </summary>
        /// <param name="id">Station ID</param>
        Task DeactivateAsync(string id);
        
        Task UpdateDetailsAsync(string id, StationDto.StationDetailsUpdateDto dto);

        Task UpsertScheduleAsync(string id, StationDto.StationScheduleUpsertDto dto);

        Task UpsertCapacityAsync(string id, StationDto.StationCapacityUpsertDto dto);

        Task BlockSlotAsync(string id, StationDto.SlotBlockRequest request);
    }
}

