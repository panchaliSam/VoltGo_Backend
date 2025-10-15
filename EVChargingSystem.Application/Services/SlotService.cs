// ============================================================================
// File: SlotService.cs
// Description: Service implementation for slot management operations
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Services
{
    /// <summary>
    /// Service implementation for managing charging time slots
    /// </summary>
    public class SlotService : ISlotService
    {
        private readonly ISlotRepository _slotRepository;

        /// <summary>
        /// Initializes a new instance of the SlotService class
        /// </summary>
        /// <param name="slotRepository">Slot repository for data access</param>
        public SlotService(ISlotRepository slotRepository)
        {
            _slotRepository = slotRepository;
        }

        /// <summary>
        /// Gets a slot by its unique identifier
        /// </summary>
        /// <param name="id">Slot ID</param>
        /// <returns>Slot object if found, null otherwise</returns>
        public async Task<Slot?> GetByIdAsync(string id) =>
            await _slotRepository.GetByIdAsync(id);

        /// <summary>
        /// Retrieves all slots from the system
        /// </summary>
        /// <returns>Collection of all slots</returns>
        public async Task<IEnumerable<Slot>> GetAllAsync() =>
            await _slotRepository.GetAllAsync();

        /// <summary>
        /// Gets all slots for a specific charging station
        /// </summary>
        /// <param name="stationId">Station ID</param>
        /// <returns>Collection of slots for the specified station</returns>
        public async Task<IEnumerable<Slot>> GetByStationIdAsync(string stationId) =>
            await _slotRepository.GetByStationIdAsync(stationId);

        /// <summary>
        /// Gets available slots for a station within a time range
        /// </summary>
        /// <param name="stationId">Station ID</param>
        /// <param name="startTime">Start time of the range</param>
        /// <param name="endTime">End time of the range</param>
        /// <returns>Collection of available slots</returns>
        public async Task<IEnumerable<Slot>> GetAvailableSlotsAsync(string stationId, DateTime startTime, DateTime endTime) =>
            await _slotRepository.GetAvailableSlotsAsync(stationId, startTime, endTime);

        /// <summary>
        /// Creates a new slot with validation for time constraints
        /// </summary>
        /// <param name="slot">Slot object to create</param>
        /// <returns>Created slot object</returns>
        /// <exception cref="InvalidOperationException">Thrown when slot times are invalid</exception>
        public async Task<Slot?> CreateAsync(Slot slot)
        {
            // Validate slot times
            if (slot.StartTime >= slot.EndTime)
            {
                throw new InvalidOperationException("Start time must be before end time");
            }

            if (slot.StartTime <= DateTime.UtcNow)
            {
                throw new InvalidOperationException("Slot cannot be created for past times");
            }

            return await _slotRepository.CreateAsync(slot);
        }

        /// <summary>
        /// Updates an existing slot with validation for time constraints
        /// </summary>
        /// <param name="id">Slot ID</param>
        /// <param name="slot">Updated slot object</param>
        /// <returns>Updated slot object</returns>
        /// <exception cref="InvalidOperationException">Thrown when slot times are invalid</exception>
        public async Task<Slot?> UpdateAsync(string id, Slot slot)
        {
            // Validate slot times
            if (slot.StartTime >= slot.EndTime)
            {
                throw new InvalidOperationException("Start time must be before end time");
            }

            return await _slotRepository.UpdateAsync(id, slot);
        }

        /// <summary>
        /// Deletes a slot from the system
        /// </summary>
        /// <param name="id">Slot ID</param>
        /// <returns>True if deletion successful, false otherwise</returns>
        public async Task<bool> DeleteAsync(string id)
        {
            // Check if slot has active reservations
            // This would require checking reservations, but for now we'll allow deletion
            return await _slotRepository.DeleteAsync(id);
        }

        /// <summary>
        /// Sets the availability flag of a slot by its ID.
        /// </summary>
        /// <param name="slotId">The slot ID.</param>
        /// <param name="isAvailable">Whether the slot should be available.</param>
        public async Task SetAvailabilityAsync(string slotId, bool isAvailable)
        {
            if (string.IsNullOrWhiteSpace(slotId))
                throw new ArgumentException("Slot ID is required", nameof(slotId));

            var slot = await _slotRepository.GetByIdAsync(slotId);
            if (slot == null)
                throw new KeyNotFoundException("Slot not found.");

            // No-op if already at desired state
            if (slot.IsAvailable == isAvailable)
                return;

            slot.IsAvailable = isAvailable;
            await _slotRepository.UpdateAsync(slotId, slot);
        }
    }
}

