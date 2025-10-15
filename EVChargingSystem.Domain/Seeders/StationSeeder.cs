// ============================================================================
// File: StationSeeder.cs
// Description: Seeds ChargingStation with Sri Lankan locations
// ============================================================================

using EVChargingSystem.Domain.Entities;
using EVChargingSystem.Domain.Enums;
using MongoDB.Bson;
using MongoDB.Driver;

namespace EVChargingSystem.Domain.Seeders
{
    public static class StationSeeder
    {
        private const string Collection = "ChargingStation";

        public static async Task SeedAsync(IMongoDatabase db)
        {
            var col = db.GetCollection<ChargingStation>(Collection);
            var exists = await col.Find(_ => true).Limit(1).AnyAsync();
            if (exists) return;

            var stations = new List<ChargingStation>
            {
                new()
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    Name = "Colombo Fort EV Hub",
                    Type = StationType.DC,
                    Location = "Colombo Fort, Colombo 01",
                    Latitude = 6.9355,
                    Longitude = 79.8428,
                    AvailableSlots = 6,
                    IsActive = true
                },
                new()
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    Name = "Kandy City Centre Charge",
                    Type = StationType.AC,
                    Location = "Dalada Veediya, Kandy",
                    Latitude = 7.2906,
                    Longitude = 80.6337,
                    AvailableSlots = 8,
                    IsActive = true
                },
                new()
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    Name = "Galle Dutch Fort Station",
                    Type = StationType.DC,
                    Location = "Rampart Street, Galle Fort",
                    Latitude = 6.0260,
                    Longitude = 80.2170,
                    AvailableSlots = 4,
                    IsActive = true
                },
                new()
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    Name = "Jaffna Town EV Point",
                    Type = StationType.AC,
                    Location = "Hospital Road, Jaffna",
                    Latitude = 9.6615,
                    Longitude = 80.0255,
                    AvailableSlots = 5,
                    IsActive = true
                },
                new()
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    Name = "Negombo Beach Road Charge",
                    Type = StationType.AC,
                    Location = "Lewis Place, Negombo",
                    Latitude = 7.2312,
                    Longitude = 79.8385,
                    AvailableSlots = 6,
                    IsActive = true
                },
                new()
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    Name = "Matara City Charge",
                    Type = StationType.DC,
                    Location = "Matara Bus Stand, Matara",
                    Latitude = 5.9485,
                    Longitude = 80.5469,
                    AvailableSlots = 3,
                    IsActive = true
                }
            };

            await col.InsertManyAsync(stations);
        }
    }
}
