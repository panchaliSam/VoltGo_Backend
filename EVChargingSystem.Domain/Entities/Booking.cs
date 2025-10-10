// ============================================================================
// File: Booking.cs
// Description: Domain entity representing a charging station booking/reservation
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EVChargingSystem.Domain.Entities
{
    /// <summary>
    /// Represents a booking/reservation for a charging station slot
    /// </summary>
    public class Booking
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;       // MongoDB ObjectId
        
        [Required]
        public string OwnerNIC { get; set; } = string.Empty; // Link to EV Owner
        
        [Required]
        public string StationId { get; set; } = string.Empty; // Link to Charging Station
        
        [Required]
        public string SlotId { get; set; } = string.Empty;   // Link to specific slot
        
        [Required]
        public DateTime ReservationDate { get; set; }        // Booking date & time
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Pending";      // Pending, Confirmed, Cancelled, Completed
        public string? QRCode { get; set; }                  // QR code for mobile app
        public string? Notes { get; set; }
        public DateTime? ConfirmedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime? CancelledAt { get; set; }
        
        // Validation properties
        public bool CanBeModified => Status == "Pending" && 
            ReservationDate > DateTime.UtcNow.AddHours(12);
        
        public bool CanBeCancelled => Status == "Pending" && 
            ReservationDate > DateTime.UtcNow.AddHours(12);
        
        public bool IsWithin7Days => ReservationDate <= DateTime.UtcNow.AddDays(7);
    }
}
