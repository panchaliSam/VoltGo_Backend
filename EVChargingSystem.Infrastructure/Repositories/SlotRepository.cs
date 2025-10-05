using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;
using EVChargingSystem.Infrastructure.Persistence;
using MongoDB.Driver;

namespace EVChargingSystem.Infrastructure.Repositories
{
    public class SlotRepository : ISlotRepository
    {
        private readonly IMongoCollection<Slot> _slots;

        public SlotRepository(MongoDbContext context)
        {
            _slots = context.Slots;
        }

        public async Task<Slot?> GetByIdAsync(string id) =>
            await _slots.Find(s => s.Id == id).FirstOrDefaultAsync();

        public async Task<IEnumerable<Slot>> GetAllAsync() =>
            await _slots.Find(_ => true).ToListAsync();

        public async Task<IEnumerable<Slot>> GetByStationIdAsync(string stationId) =>
            await _slots.Find(s => s.StationId == stationId).ToListAsync();

        public async Task<IEnumerable<Slot>> GetAvailableSlotsAsync(string stationId, DateTime startTime, DateTime endTime) =>
            await _slots.Find(s => 
                s.StationId == stationId && 
                s.IsAvailable && 
                s.StartTime >= startTime && 
                s.EndTime <= endTime).ToListAsync();

        public async Task<Slot?> CreateAsync(Slot slot)
        {
            await _slots.InsertOneAsync(slot);
            return slot;
        }

        public async Task<Slot?> UpdateAsync(string id, Slot slot)
        {
            var result = await _slots.ReplaceOneAsync(s => s.Id == id, slot);
            return result.IsAcknowledged ? slot : null;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var result = await _slots.DeleteOneAsync(s => s.Id == id);
            return result.IsAcknowledged && result.DeletedCount > 0;
        }
    }
}

