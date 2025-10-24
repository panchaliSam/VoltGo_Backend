// ============================================================================
// File: StationRepository.cs
// Description: MongoDB repository implementation for charging station data persistence
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using EVChargingSystem.Application.DTOs;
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

        public Task UpdateDetailsAsync(string id, StationDto.StationDetailsUpdateDto dto)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("id is required", nameof(id));
            if (dto is null) throw new ArgumentNullException(nameof(dto));

            var filter = Builders<ChargingStation>.Filter.Eq(s => s.Id, id);
            var updates = BuildSetUpdates(dto);
            if (updates.Count == 0) return Task.CompletedTask;

            var update = Builders<ChargingStation>.Update.Combine(updates);
            return _stations.UpdateOneAsync(filter, update);
        }

        public Task UpsertScheduleAsync(string id, StationDto.StationScheduleUpsertDto dto)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("id is required", nameof(id));
            if (dto is null) throw new ArgumentNullException(nameof(dto));

            var filter = Builders<ChargingStation>.Filter.Eq(s => s.Id, id);
            var updates = new List<UpdateDefinition<ChargingStation>>();

            // Prefer updating into a nested "Schedule" subdocument if present,
            // otherwise set properties at root that match the DTO fields.
            var scheduleDoc = ToBsonDocumentIgnoringNulls(dto);
            if (scheduleDoc.ElementCount > 0)
            {
                updates.Add(Builders<ChargingStation>.Update.Set("Schedule", scheduleDoc));
            }

            if (updates.Count == 0) return Task.CompletedTask;
            var update = Builders<ChargingStation>.Update.Combine(updates);
            return _stations.UpdateOneAsync(filter, update);
        }

        public Task UpsertCapacityAsync(string id, StationDto.StationCapacityUpsertDto dto)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("id is required", nameof(id));
            if (dto is null) throw new ArgumentNullException(nameof(dto));

            var filter = Builders<ChargingStation>.Filter.Eq(s => s.Id, id);
            var updates = new List<UpdateDefinition<ChargingStation>>();

            // Set a nested "Capacity" document if that structure exists; otherwise set matching fields at root.
            var capacityDoc = ToBsonDocumentIgnoringNulls(dto);
            if (capacityDoc.ElementCount > 0)
            {
                updates.Add(Builders<ChargingStation>.Update.Set("Capacity", capacityDoc));
            }

            if (updates.Count == 0) return Task.CompletedTask;
            var update = Builders<ChargingStation>.Update.Combine(updates);
            return _stations.UpdateOneAsync(filter, update);
        }

        public Task BlockSlotAsync(string id, StationDto.SlotBlockRequest request)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("id is required", nameof(id));
            if (request is null) throw new ArgumentNullException(nameof(request));

            var filter = Builders<ChargingStation>.Filter.Eq(s => s.Id, id);

            // Append a block window into an array called "BlockedSlots".
            // If the array doesn't exist, MongoDB will create it.
            var blockDoc = new MongoDB.Bson.BsonDocument
            {
                { "PhysicalSlotNumber", request.PhysicalSlotNumber },
                { "StartTimeUtc", request.StartTimeUtc },
                { "EndTimeUtc", request.EndTimeUtc },
                { "Reason", request.Reason ?? string.Empty },
                { "CreatedAt", DateTime.UtcNow }
            };

            var update = Builders<ChargingStation>.Update.Push("BlockedSlots", blockDoc);
            return _stations.UpdateOneAsync(filter, update);
        }

        private static List<UpdateDefinition<ChargingStation>> BuildSetUpdates<TDto>(TDto dto)
        {
            var updates = new List<UpdateDefinition<ChargingStation>>();
            if (dto is null) return updates;

            var props = typeof(TDto).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            foreach (var p in props)
            {
                var value = p.GetValue(dto);
                if (value == null) continue;

                // Use the property name as the target field; assumes DTO and entity share names.
                updates.Add(Builders<ChargingStation>.Update.Set(p.Name, value));
            }
            return updates;
        }

        private static MongoDB.Bson.BsonDocument ToBsonDocumentIgnoringNulls(object obj)
        {
            var doc = new MongoDB.Bson.BsonDocument();
            if (obj is null) return doc;

            var props = obj.GetType().GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            foreach (var p in props)
            {
                var value = p.GetValue(obj);
                if (value == null) continue;
                doc[p.Name] = MongoDB.Bson.BsonValue.Create(value);
            }
            return doc;
        }
    }
}
