// ============================================================================
// File: ChargingStation.cs
// Description: Domain entity representing an electric vehicle charging station
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EVChargingSystem.Domain.Entities
{
    /// <summary>
    /// Represents an electric vehicle charging station entity
    /// </summary>
    public class ChargingStation
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        public string Type { get; set; } = "AC"; // AC or DC
        
        [Required]
        [StringLength(200, MinimumLength = 5)]
        public string Location { get; set; } = string.Empty;
        
       
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        [Range(0, 50)]
        public int AvailableSlots { get; set; } = 0;
        
        public bool IsActive { get; set; } = true;
    }
}
