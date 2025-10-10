// ============================================================================
// File: MongoDBContext.cs
// Description: MongoDB database context providing access to collections
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MongoDB.Driver;
using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Infrastructure.Persistence
{
    /// <summary>
    /// MongoDB database context class providing access to database collections
    /// </summary>
    public class MongoDbContext
    {
        private readonly IMongoDatabase _db;

        /// <summary>
        /// Initializes a new instance of the MongoDbContext class
        /// </summary>
        /// <param name="settings">MongoDB connection and database settings</param>
        public MongoDbContext(MongoDbSettings settings)
        {
            var client = new MongoClient(settings.ConnectionString);
            _db = client.GetDatabase(settings.DatabaseName);
        }

        /// <summary>
        /// Gets the Users collection from MongoDB
        /// </summary>
        public IMongoCollection<User> Users => _db.GetCollection<User>("Users");
        
        /// <summary>
        /// Gets the Stations collection from MongoDB
        /// </summary>
        public IMongoCollection<ChargingStation> Stations => _db.GetCollection<ChargingStation>("Stations");
        
        /// <summary>
        /// Gets the Bookings collection from MongoDB
        /// </summary>
        public IMongoCollection<Booking> Bookings => _db.GetCollection<Booking>("Bookings");
        
        /// <summary>
        /// Gets the Slots collection from MongoDB
        /// </summary>
        public IMongoCollection<Slot> Slots => _db.GetCollection<Slot>("Slots");
    }
}
