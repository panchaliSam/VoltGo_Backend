// ============================================================================
// File: DatabaseSeeder.cs
// Description: Orchestrates MongoDB seed data for all domain entities
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using MongoDB.Driver;

namespace EVChargingSystem.Domain.Seeders
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(IMongoDatabase db)
        {
            // Order matters due to references
            await UserSeeder.SeedAsync(db);
            await StationSeeder.SeedAsync(db);
            await SlotSeeder.SeedAsync(db);
            await BookingSeeder.SeedAsync(db);
        }
    }
}