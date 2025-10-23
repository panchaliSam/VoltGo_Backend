// ============================================================================
// File: StationSeeder.cs
// Description: Seeder for EV charging stations with physical connector states
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using EVChargingSystem.Domain.Entities;
using EVChargingSystem.Domain.Enums;
using MongoDB.Driver;

namespace EVChargingSystem.Domain.Seeders
{
    public static class StationSeeder
    {
        private const string Collection = "ChargingStations";

        public static async Task SeedAsync(IMongoDatabase db)
        {
            var stationsCol = db.GetCollection<ChargingStation>(Collection);

            // If anything exists, assume already seeded
            var exists = await stationsCol.Find(_ => true).Limit(1).AnyAsync();
            if (exists) return;

            var station1 = new ChargingStation
            {
                Name = "Kandy City Centre Charge",
                Type = ConnectorType.AC,
                Location = "Kandy City Centre, Sri Lanka",
                Latitude = 7.2916,
                Longitude = 80.6350,
                IsActive = true,
                PhysicalSlots = new List<StationPhysicalSlot>
                {
                    new StationPhysicalSlot { Number = 1, IsActive = true, Label = "AC-1", ConnectorType = "Type2", MaxKw = 22 },
                    new StationPhysicalSlot { Number = 2, IsActive = true, Label = "AC-2", ConnectorType = "Type2", MaxKw = 22 },
                    new StationPhysicalSlot { Number = 3, IsActive = true, Label = "AC-3", ConnectorType = "Type2", MaxKw = 22 },
                    new StationPhysicalSlot { Number = 4, IsActive = true, Label = "AC-4", ConnectorType = "Type2", MaxKw = 22 }
                },
                AvailableSlots = 4,
            };

            var station2 = new ChargingStation
            {
                Name = "Colombo Port City FastCharge",
                Type = ConnectorType.DC,
                Location = "Colombo Port City, Western Province",
                Latitude = 6.9271,
                Longitude = 79.8612,
                IsActive = true,
                PhysicalSlots = new List<StationPhysicalSlot>
                {
                    new StationPhysicalSlot { Number = 1, IsActive = true,  Label = "DC-1", ConnectorType = "CCS2", MaxKw = 50 },
                    new StationPhysicalSlot { Number = 2, IsActive = false, Label = "DC-2", ConnectorType = "CCS2", MaxKw = 50 }
                },
                AvailableSlots = 1,
            };

            await stationsCol.InsertManyAsync(new[] { station1, station2 });
        }
    }
}