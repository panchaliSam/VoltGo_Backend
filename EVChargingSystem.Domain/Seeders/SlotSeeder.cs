// ============================================================================
// File: SlotSeeder.cs
// Description: Seeds Slots per station over next few days (Sri Lanka)
// ============================================================================

using EVChargingSystem.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Driver;

namespace EVChargingSystem.Domain.Seeders
{
    public static class SlotSeeder
    {
        private const string StationCollection = "ChargingStation";
        private const string SlotCollection = "Slot";

        public static async Task SeedAsync(IMongoDatabase db)
        {
            var slotsCol = db.GetCollection<Slot>(SlotCollection);
            var exists = await slotsCol.Find(_ => true).Limit(1).AnyAsync();
            if (exists) return;

            var stationCol = db.GetCollection<ChargingStation>(StationCollection);
            var stations = await stationCol.Find(_ => true).ToListAsync();

            // Seed 4 slots per station for the next 3 days
            var seedDays = new[] { 1, 2, 3 }; // days from today
            var timePairs = new (int startHour, int endHour)[] {
                (8,10), (10,12), (14,16), (18,20)
            };

            var toInsert = new List<Slot>();
            foreach (var st in stations)
            {
                foreach (var d in seedDays)
                {
                    foreach (var (startHour, endHour) in timePairs)
                    {
                        var start = DateTime.UtcNow.Date.AddDays(d).AddHours(startHour);
                        var end   = DateTime.UtcNow.Date.AddDays(d).AddHours(endHour);

                        toInsert.Add(new Slot
                        {
                            Id = ObjectId.GenerateNewId().ToString(),
                            ReservationDate = start.Date,
                            StartTime = start,
                            EndTime = end,
                            Description = $"Standard slot {startHour:00}:00–{endHour:00}:00",
                            IsAvailable = true,
                            StationId = st.Id
                        });
                    }
                }
            }

            await slotsCol.InsertManyAsync(toInsert);

            // Optional: adjust AvailableSlots to reflect seeded slots per upcoming day (not strictly needed)
            // Here we keep AvailableSlots as a simple capacity indicator, not exact future count.
        }
    }
}
