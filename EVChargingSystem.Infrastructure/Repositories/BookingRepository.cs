using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;
using EVChargingSystem.Infrastructure.Persistence;
using MongoDB.Driver;

namespace EVChargingSystem.Infrastructure.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly IMongoCollection<Booking> _bookings;

        public BookingRepository(MongoDbContext context)
        {
            _bookings = context.Bookings;
        }

        public async Task<Booking?> GetByIdAsync(string id) =>
            await _bookings.Find(b => b.Id == id).FirstOrDefaultAsync();

        public async Task<IEnumerable<Booking>> GetAllAsync() =>
            await _bookings.Find(_ => true).ToListAsync();

        public async Task<IEnumerable<Booking>> GetByOwnerNICAsync(string nic) =>
            await _bookings.Find(b => b.OwnerNIC == nic).ToListAsync();

        public async Task<IEnumerable<Booking>> GetByStationIdAsync(string stationId) =>
            await _bookings.Find(b => b.StationId == stationId).ToListAsync();

        public async Task CreateAsync(Booking booking) =>
            await _bookings.InsertOneAsync(booking);

        public async Task UpdateAsync(string id, Booking booking) =>
            await _bookings.ReplaceOneAsync(b => b.Id == id, booking);

        public async Task DeleteAsync(string id) =>
            await _bookings.DeleteOneAsync(b => b.Id == id);
    }
}

