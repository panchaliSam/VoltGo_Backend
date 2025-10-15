using EVChargingSystem.Domain.Entities;
using EVChargingSystem.Domain.Enums;
using MongoDB.Bson;
using MongoDB.Driver;

namespace EVChargingSystem.Domain.Seeders
{
    public static class UserSeeder
    {
        private const string Collection = "User"; // default by class name

        public static async Task SeedAsync(IMongoDatabase db)
        {
            var col = db.GetCollection<User>(Collection);
            var exists = await col.Find(_ => true).Limit(1).AnyAsync();
            if (exists) return;

            // NOTE: Store password hashes; keep Password as empty (server never stores raw passwords)
            string Hash(string pwd) => BCrypt.Net.BCrypt.HashPassword(pwd);

            var users = new List<User>
            {
                new()
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    Email = "admin@voltgo.lk",
                    Phone = "+94711234567",
                    Password = string.Empty,
                    PasswordHash = Hash("Admin@123"),
                    Role = RoleType.ADMIN,
                    IsActive = true,
                    FullName = "System Admin",
                    Address = "Colombo 01, Sri Lanka",
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    Email = "backoffice@voltgo.lk",
                    Phone = "+94772223344",
                    Password = string.Empty,
                    PasswordHash = Hash("Backoffice@123"),
                    Role = RoleType.BACKOFFICE_OPERATOR,
                    IsActive = true,
                    FullName = "Back Office Operator",
                    Address = "Colombo 03, Sri Lanka",
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    Email = "operator.kandy@voltgo.lk",
                    Phone = "+94770011223",
                    Password = string.Empty,
                    PasswordHash = Hash("StationOp@123"),
                    Role = RoleType.STATION_OPERATOR,
                    IsActive = true,
                    FullName = "Kandy Station Operator",
                    Address = "Peradeniya Rd, Kandy",
                    CreatedAt = DateTime.UtcNow
                },
                // EV Owners (Sri Lankan NIC - old (9V) and new (12) styles)
                new()
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    Email = "panchali@email.com",
                    Phone = "+94707789098",
                    Password = string.Empty,
                    PasswordHash = Hash("Panchali@123"),
                    Role = RoleType.EV_OWNER,
                    IsActive = true,
                    NIC = "123456788V",
                    FullName = "Panchali Samarasinghe",
                    Address = "123 Main Street, Colombo 07",
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    Email = "kasun.perera@example.lk",
                    Phone = "+94771234567",
                    Password = string.Empty,
                    PasswordHash = Hash("Kasun@123"),
                    Role = RoleType.EV_OWNER,
                    IsActive = true,
                    NIC = "199012345678",
                    FullName = "Kasun Perera",
                    Address = "Galle Road, Dehiwala",
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = ObjectId.GenerateNewId().ToString(),
                    Email = "narmada.jay@example.lk",
                    Phone = "+94763456789",
                    Password = string.Empty,
                    PasswordHash = Hash("Narmada@123"),
                    Role = RoleType.EV_OWNER,
                    IsActive = true,
                    NIC = "987654321V",
                    FullName = "Narmada Jayasinghe",
                    Address = "Katugastota, Kandy",
                    CreatedAt = DateTime.UtcNow
                }
            };

            await col.InsertManyAsync(users);
        }
    }
}
