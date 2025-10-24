// ============================================================================
// File: Booking.cs
// Description: Domain entity for EV charging reservation (no external SlotId)
// Author: EV Charging System Team
// Created: 2025
// ============================================================================
using System.ComponentModel.DataAnnotations;
using EVChargingSystem.Domain.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EVChargingSystem.Domain.Entities
{
    /// <summary>
    /// A booking ties a user to a station's physical connector number for a
    /// specific date and time range. We no longer rely on a separate SlotId.
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Booking
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        // Who booked (derive from JWT server-side; never trust client)
        [Required]
        public string OwnerNIC { get; set; } = string.Empty;

        // Where: station
        [Required]
        public string StationId { get; set; } = string.Empty;

        // Which *physical* connector/slot (1..n from ChargingStation.PhysicalSlots)
        [Required]
        [Range(1, 200)] // generous upper bound
        public int PhysicalSlotNumber { get; set; }

        // Service date (UTC date component for grouping/search)
        [Required]
        public DateTime ReservationDate { get; set; } // recommended: store as UTC .Date

        // Exact time range (UTC). Must satisfy StartTime < EndTime
        [Required]
        public DateTime StartTime { get; set; } // UTC

        [Required]
        public DateTime EndTime { get; set; }   // UTC

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Pending, Confirmed, Cancelled, Completed
        [Required]
        [BsonRepresentation(BsonType.String)]
        public StatusType Status { get; set; } = StatusType.Pending;

        public string? QRCode { get; set; }
        public string? Notes { get; set; }
        public DateTime? ConfirmedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime? CancelledAt { get; set; }

        // Derived flags (not persisted)
        [BsonIgnore]
        public bool CanBeModified =>
            Status == StatusType.Pending && StartTime > DateTime.UtcNow.AddHours(12);

        [BsonIgnore]
        public bool CanBeCancelled =>
            Status == StatusType.Pending && StartTime > DateTime.UtcNow.AddHours(12);

        [BsonIgnore]
        public bool IsWithin7Days =>
            StartTime <= DateTime.UtcNow.AddDays(7);
    }
}