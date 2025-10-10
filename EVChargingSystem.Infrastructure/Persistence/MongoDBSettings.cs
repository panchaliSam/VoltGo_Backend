// ============================================================================
// File: MongoDBSettings.cs
// Description: Configuration class for MongoDB connection settings
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EVChargingSystem.Infrastructure.Persistence
{
    /// <summary>
    /// Configuration class containing MongoDB connection settings
    /// </summary>
    public class MongoDbSettings
    {
        /// <summary>
        /// Gets or sets the MongoDB connection string
        /// </summary>
        public string ConnectionString { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets the MongoDB database name
        /// </summary>
        public string DatabaseName { get; set; } = string.Empty;
    }
}

