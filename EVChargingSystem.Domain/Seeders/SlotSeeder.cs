// ============================================================================
// File: SlotSeeder.cs
// Description: Seeds 1-hour slots (08:00–22:00) per station for next 7 days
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
            if (exists) return; // already seeded

            var stationCol = db.GetCollection<ChargingStation>(StationCollection);
            var stations = await stationCol.Find(_ => true).ToListAsync();
            if (stations.Count == 0) return;

            // Station open hours
            var openHour = 8;   // 8 AM inclusive
            var closeHour = 22; // 10 PM exclusive
            var daysToSeed = 7; // number of days from today

            var toInsert = new List<Slot>();

            for (int d = 0; d < daysToSeed; d++)
            {
                var date = DateTime.UtcNow.Date.AddDays(d);

                foreach (var st in stations)
                {
                    for (int h = openHour; h < closeHour; h++)
                    {
                        var start = date.AddHours(h);
                        var end = date.AddHours(h + 1);

                        toInsert.Add(new Slot
                        {
                            Id = ObjectId.GenerateNewId().ToString(),
                            ReservationDate = date,
                            StartTime = start,
                            EndTime = end,
                            Description = $"Slot {h:00}:00–{(h + 1):00}:00 on {date:yyyy-MM-dd}",
                            IsAvailable = true,
                            StationId = st.Id
                        });
                    }
                }
            }

            await slotsCol.InsertManyAsync(toInsert);

            // Optional: keep AvailableSlots as a simple indicator, not recalculated here.
        }
    }
}
