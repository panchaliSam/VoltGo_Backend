// ============================================================================
// File: StationRepository.cs
// Description: MongoDB repository implementation for charging station data persistence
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
    /// MongoDB repository implementation for charging station data operations
    /// </summary>
    public class StationRepository : IStationRepository
    {
        private readonly IMongoCollection<ChargingStation> _stations;

        /// <summary>
        /// Initializes a new instance of the StationRepository class
        /// </summary>
        /// <param name="context">MongoDB context for database access</param>
        public StationRepository(IMongoDatabase database)
        {
            _stations = database.GetCollection<ChargingStation>("ChargingStation");
        }

        /// <summary>
        /// Retrieves a charging station by its unique identifier from MongoDB
        /// </summary>
        /// <param name="id">Station ID</param>
        /// <returns>ChargingStation object if found, null otherwise</returns>
        public async Task<ChargingStation?> GetByIdAsync(string id) =>
            await _stations.Find(s => s.Id == id).FirstOrDefaultAsync();

        /// <summary>
        /// Retrieves all charging stations from MongoDB
        /// </summary>
        /// <returns>Collection of all charging stations</returns>
        public async Task<IEnumerable<ChargingStation>> GetAllAsync() =>
            await _stations.Find(_ => true).ToListAsync();

        /// <summary>
        /// Inserts a new charging station document into MongoDB
        /// </summary>
        /// <param name="station">ChargingStation object to insert</param>
        public async Task CreateAsync(ChargingStation station) =>
            await _stations.InsertOneAsync(station);

        /// <summary>
        /// Replaces an existing charging station document in MongoDB
        /// </summary>
        /// <param name="id">Station ID</param>
        /// <param name="station">Updated ChargingStation object</param>
        public async Task UpdateAsync(string id, ChargingStation station) =>
            await _stations.ReplaceOneAsync(s => s.Id == id, station);

        /// <summary>
        /// Deletes a charging station document from MongoDB
        /// </summary>
        /// <param name="id">Station ID</param>
        public async Task DeleteAsync(string id) =>
            await _stations.DeleteOneAsync(s => s.Id == id);
    }
}

