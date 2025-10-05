using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MongoDB.Driver;
using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Infrastructure.Persistence
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _db;

        public MongoDbContext(MongoDbSettings settings)
        {
            var client = new MongoClient(settings.ConnectionString);
            _db = client.GetDatabase(settings.DatabaseName);
        }

        public IMongoCollection<User> Users => _db.GetCollection<User>("Users");
        public IMongoCollection<EVOwner> Owners => _db.GetCollection<EVOwner>("EVOwners");
        public IMongoCollection<ChargingStation> Stations => _db.GetCollection<ChargingStation>("Stations");
        public IMongoCollection<Booking> Bookings => _db.GetCollection<Booking>("Bookings");
        public IMongoCollection<Reservation> Reservations => _db.GetCollection<Reservation>("Reservations");
        public IMongoCollection<Slot> Slots => _db.GetCollection<Slot>("Slots");
    }
}
