// ============================================================================
// File: MongoDbContext.cs
// Description: Provides MongoDB client and database access via DI
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using MongoDB.Driver;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EVChargingSystem.Infrastructure.Persistence
{
    public static class MongoDbContext
    {
        public static IServiceCollection AddMongoDatabase(
            this IServiceCollection services, IConfiguration config)
        {
            var connectionString =
                config.GetConnectionString("MongoDb")
                ?? config["DatabaseSettings:ConnectionString"];

            var databaseName = config["DatabaseSettings:DatabaseName"] ?? "EVChargingSystemDB";

            var client = new MongoClient(connectionString);
            var database = client.GetDatabase(databaseName);

            services.AddSingleton<IMongoClient>(client);
            services.AddSingleton(database);
            return services;
        }

    }
}