// ============================================================================
// File: BookingSeeder.cs
// Description: Seeds Bookings linking EV Owners to real slots/stations
// ============================================================================

using EVChargingSystem.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Driver;

namespace EVChargingSystem.Domain.Seeders
{
    public static class BookingSeeder
    {
        private const string BookingCollection = "Booking";
        private const string UserCollection = "User";
        private const string SlotCollection = "Slot";
        private const string StationCollection = "ChargingStation";

        public static async Task SeedAsync(IMongoDatabase db)
        {
            var bookingCol = db.GetCollection<Booking>(BookingCollection);
            var exists = await bookingCol.Find(_ => true).Limit(1).AnyAsync();
            if (exists) return;

            var userCol = db.GetCollection<User>(UserCollection);
            var slotCol = db.GetCollection<Slot>(SlotCollection);
            var stationCol = db.GetCollection<ChargingStation>(StationCollection);

            // Pick a few EV owners
            var owners = await userCol
                .Find(u => u.Role == Domain.Enums.RoleType.EV_OWNER && u.IsActive)
                .Limit(3)
                .ToListAsync();

            if (owners.Count == 0) return;

            // Use first several available slots in the next 7 days
            var latest = DateTime.UtcNow.AddDays(7);
            var slots = await slotCol.Find(s => s.IsAvailable && s.StartTime <= latest)
                                     .SortBy(s => s.StartTime)
                                     .Limit(12)
                                     .ToListAsync();

            var bookings = new List<Booking>();
            for (int i = 0; i < Math.Min(owners.Count, slots.Count); i++)
            {
                var owner = owners[i];
                var slot = slots[i];

                // Get station id from slot
                var station = await stationCol.Find(s => s.Id == slot.StationId).FirstOrDefaultAsync();
                if (station is null) continue;

                bookings.Add(new Booking
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    OwnerNIC = owner.NIC ?? string.Empty,
                    StationId = station.Id,
                    SlotId = slot.Id,
                    ReservationDate = slot.StartTime, // align with slot
                    CreatedAt = DateTime.UtcNow,
                    Status = "Pending",
                    Notes = $"Seeded booking for {owner.FullName} at {station.Name}",
                    QRCode = null,
                    ConfirmedAt = null,
                    CompletedAt = null,
                    CancelledAt = null
                });

                // Mark slot as not available
                var update = Builders<Slot>.Update.Set(s => s.IsAvailable, false);
                await slotCol.UpdateOneAsync(s => s.Id == slot.Id, update);
            }

            if (bookings.Count > 0)
                await bookingCol.InsertManyAsync(bookings);
        }
    }
}
