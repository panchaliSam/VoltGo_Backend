// ============================================================================
// File: SlotRepository.cs
// Description: MongoDB repository implementation for slot data persistence
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;
using EVChargingSystem.Infrastructure.Persistence;
using MongoDB.Driver;

namespace EVChargingSystem.Infrastructure.Repositories
{
    /// <summary>
    /// MongoDB repository implementation for slot data operations
    /// </summary>
    public class SlotRepository : ISlotRepository
    {
        private readonly IMongoCollection<Slot> _slots;

        /// <summary>
        /// Initializes a new instance of the SlotRepository class
        /// </summary>
        /// <param name="context">MongoDB context for database access</param>
        public SlotRepository(IMongoDatabase database)
        {
            _slots = database.GetCollection<Slot>("Slots");
        }

        /// <summary>
        /// Retrieves a slot by its unique identifier from MongoDB
        /// </summary>
        /// <param name="id">Slot ID</param>
        /// <returns>Slot object if found, null otherwise</returns>
        public async Task<Slot?> GetByIdAsync(string id) =>
            await _slots.Find(s => s.Id == id).FirstOrDefaultAsync();

        /// <summary>
        /// Retrieves all slots from MongoDB
        /// </summary>
        /// <returns>Collection of all slots</returns>
        public async Task<IEnumerable<Slot>> GetAllAsync() =>
            await _slots.Find(_ => true).ToListAsync();

        /// <summary>
        /// Retrieves all slots for a specific charging station from MongoDB
        /// </summary>
        /// <param name="stationId">Station ID</param>
        /// <returns>Collection of slots for the specified station</returns>
        public async Task<IEnumerable<Slot>> GetByStationIdAsync(string stationId) =>
            await _slots.Find(s => s.StationId == stationId).ToListAsync();

        /// <summary>
        /// Retrieves available slots for a station within a time range from MongoDB
        /// </summary>
        /// <param name="stationId">Station ID</param>
        /// <param name="startTime">Start time of the range</param>
        /// <param name="endTime">End time of the range</param>
        /// <returns>Collection of available slots matching the criteria</returns>
        public async Task<IEnumerable<Slot>> GetAvailableSlotsAsync(string stationId, DateTime startTime, DateTime endTime) =>
            await _slots.Find(s => 
                s.StationId == stationId && 
                s.IsAvailable && 
                s.StartTime >= startTime && 
                s.EndTime <= endTime).ToListAsync();

        /// <summary>
        /// Inserts a new slot document into MongoDB
        /// </summary>
        /// <param name="slot">Slot object to insert</param>
        /// <returns>Created slot object</returns>
        public async Task<Slot?> CreateAsync(Slot slot)
        {
            await _slots.InsertOneAsync(slot);
            return slot;
        }

        /// <summary>
        /// Replaces an existing slot document in MongoDB
        /// </summary>
        /// <param name="id">Slot ID</param>
        /// <param name="slot">Updated slot object</param>
        /// <returns>Updated slot object if successful, null otherwise</returns>
        public async Task<Slot?> UpdateAsync(string id, Slot slot)
        {
            var result = await _slots.ReplaceOneAsync(s => s.Id == id, slot);
            return result.IsAcknowledged ? slot : null;
        }

        /// <summary>
        /// Deletes a slot document from MongoDB
        /// </summary>
        /// <param name="id">Slot ID</param>
        /// <returns>True if deletion successful, false otherwise</returns>
        public async Task<bool> DeleteAsync(string id)
        {
            var result = await _slots.DeleteOneAsync(s => s.Id == id);
            return result.IsAcknowledged && result.DeletedCount > 0;
        }
    }
}

