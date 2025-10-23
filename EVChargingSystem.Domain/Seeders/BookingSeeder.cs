// ============================================================================
// File: BookingSeeder.cs
// Description: Seeder for sample EV charging bookings (station + slot number)
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using EVChargingSystem.Domain.Entities;
using EVChargingSystem.Domain.Enums;
using MongoDB.Driver;

namespace EVChargingSystem.Domain.Seeders
{
    public static class BookingSeeder
    {
        private const string BookingsCollection = "Bookings";
        private const string StationsCollection = "ChargingStations";

        public static async Task SeedAsync(IMongoDatabase db)
        {
            var bookingsCol = db.GetCollection<Booking>(BookingsCollection);
            var stationsCol = db.GetCollection<ChargingStation>(StationsCollection);

            // If anything exists, assume already seeded
            var exists = await bookingsCol.Find(_ => true).Limit(1).AnyAsync();
            if (exists) return;

            // Ensure stations are present (depends on StationSeeder)
            var stations = await stationsCol.Find(_ => true).ToListAsync();
            if (!stations.Any()) return;

            var kandyStation   = stations.FirstOrDefault(s => s.Name.Contains("Kandy",   StringComparison.OrdinalIgnoreCase));
            var colomboStation = stations.FirstOrDefault(s => s.Name.Contains("Colombo", StringComparison.OrdinalIgnoreCase));

            var now = DateTime.UtcNow;

            var booking1 = new Booking
            {
                // EV Owner: Panchali (from UserSeeder)
                OwnerNIC = "123456788V",

                // Kandy station, slot #1
                StationId = kandyStation?.Id ?? string.Empty,
                PhysicalSlotNumber = 1,

                ReservationDate = now.AddDays(1).Date,
                StartTime       = now.AddDays(1).Date.AddHours(9),
                EndTime         = now.AddDays(1).Date.AddHours(10.5),

                CreatedAt  = now,
                Status     = StatusType.Confirmed,
                QRCode     = null,
                Notes      = "Seeded booking for Panchali Samarasinghe at Kandy City Centre Charge",
                ConfirmedAt = now
            };

            var booking2 = new Booking
            {
                OwnerNIC = "123456788V",

                // Colombo station, slot #2
                StationId = colomboStation?.Id ?? string.Empty,
                PhysicalSlotNumber = 2,

                ReservationDate = now.AddDays(2).Date,
                StartTime       = now.AddDays(2).Date.AddHours(14),
                EndTime         = now.AddDays(2).Date.AddHours(15.5),

                CreatedAt = now,
                Status    = StatusType.Pending,
                Notes     = "Seeded booking for test user at Colombo Port City"
            };

            // Guard against missing station IDs to avoid inserting invalid data
            var toInsert = new List<Booking> { booking1, booking2 }
                .Where(b => !string.IsNullOrWhiteSpace(b.StationId))
                .ToList();

            if (toInsert.Count > 0)
                await bookingsCol.InsertManyAsync(toInsert);
        }
    }
}