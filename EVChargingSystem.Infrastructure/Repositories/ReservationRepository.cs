using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;
using EVChargingSystem.Infrastructure.Persistence;
using MongoDB.Driver;

namespace EVChargingSystem.Infrastructure.Repositories
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly IMongoCollection<Reservation> _reservations;

        public ReservationRepository(MongoDbContext context)
        {
            _reservations = context.Reservations;
        }

        public async Task<Reservation?> GetByIdAsync(string id) =>
            await _reservations.Find(r => r.Id == id).FirstOrDefaultAsync();

        public async Task<IEnumerable<Reservation>> GetAllAsync() =>
            await _reservations.Find(_ => true).ToListAsync();

        public async Task<IEnumerable<Reservation>> GetByOwnerNICAsync(string ownerNIC) =>
            await _reservations.Find(r => r.OwnerNIC == ownerNIC).ToListAsync();

        public async Task<IEnumerable<Reservation>> GetByStationIdAsync(string stationId) =>
            await _reservations.Find(r => r.StationId == stationId).ToListAsync();

        public async Task<IEnumerable<Reservation>> GetBySlotIdAsync(string slotId) =>
            await _reservations.Find(r => r.SlotId == slotId).ToListAsync();

        public async Task<Reservation?> CreateAsync(Reservation reservation)
        {
            await _reservations.InsertOneAsync(reservation);
            return reservation;
        }

        public async Task<Reservation?> UpdateAsync(string id, Reservation reservation)
        {
            var result = await _reservations.ReplaceOneAsync(r => r.Id == id, reservation);
            return result.IsAcknowledged ? reservation : null;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var result = await _reservations.DeleteOneAsync(r => r.Id == id);
            return result.IsAcknowledged && result.DeletedCount > 0;
        }

        public async Task<bool> ExistsActiveReservationForStationAsync(string stationId)
        {
            var count = await _reservations.CountDocumentsAsync(r => 
                r.StationId == stationId && 
                (r.Status == "Pending" || r.Status == "Approved"));
            return count > 0;
        }
    }
}

