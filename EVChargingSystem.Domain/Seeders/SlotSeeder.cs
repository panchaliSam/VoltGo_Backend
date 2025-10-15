// ============================================================================
// File: SlotSeeder.cs
// Description: Seeds 1-hour daily template slots (08:00–22:00) per station
//              ReservationDate is null (treated as "applies every day")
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

            // Use a fixed baseline date purely to carry time-of-day.
            // Do NOT interpret the date; UI/backend should use only the TimeOfDay portion.
            var baseUtc = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // Station is open 08:00 to 22:00 -> 14 one-hour slots: [08..09], [09..10], ..., [21..22]
            var openHour = 8;   // inclusive
            var closeHour = 22; // exclusive for start time

            var toInsert = new List<Slot>(stations.Count * (closeHour - openHour));

            foreach (var st in stations)
            {
                for (var h = openHour; h < closeHour; h++)
                {
                    var start = baseUtc.AddHours(h);
                    var end   = baseUtc.AddHours(h + 1);

                    toInsert.Add(new Slot
                    {
                        Id = ObjectId.GenerateNewId().ToString(),

                        // IMPORTANT: daily template => no specific date
                        ReservationDate = null,

                        StartTime = start,
                        EndTime = end,
                        Description = $"Daily slot {h:00}:00–{(h + 1):00}:00",
                        IsAvailable = true,
                        StationId = st.Id
                    });
                }
            }

            await slotsCol.InsertManyAsync(toInsert);

            // Note: AvailableSlots on ChargingStation can remain a capacity indicator.
        }
    }
}
