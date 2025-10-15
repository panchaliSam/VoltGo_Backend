// ============================================================================
// File: Slot.cs
// Description: Domain entity representing a time slot for charging station reservations
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EVChargingSystem.Domain.Entities
{
    /// <summary>
    /// Represents a time slot for charging station reservations
    /// </summary>
    public class Slot
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;
        
        [Required]
        public DateTime? ReservationDate { get; set; }
        
        [Required]
        public DateTime StartTime { get; set; }
        
        [Required]
        public DateTime EndTime { get; set; }
        
        [StringLength(200)]
        public string Description { get; set; } = string.Empty;
        
        public bool IsAvailable { get; set; } = true;
        
        [Required]
        public string StationId { get; set; } = string.Empty; // Reference to ChargingStation
    }
}
