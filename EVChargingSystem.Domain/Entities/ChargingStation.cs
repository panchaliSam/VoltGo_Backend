// ============================================================================
// File: ChargingStation.cs
// Description: EV charging station with per-connector (physical slot) states
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using EVChargingSystem.Domain.Enums;
using EVChargingSystem.Infrastructure.Serialization;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EVChargingSystem.Domain.Entities
{
    /// <summary>
    /// Embedded model for a station's physical connector/slot (not a time slot).
    /// </summary>
    public class StationPhysicalSlot
    {
        [BsonElement("number")]
        public int Number { get; set; }                // 1, 2, 3, 4...

        [BsonElement("isActive")]
        public bool IsActive { get; set; } = true;     // Connector operational status

        // Optional metadata (safe for extension)
        [BsonElement("label")]
        public string? Label { get; set; }             // e.g., "AC-1", "DC-2"

        [BsonElement("connectorType")]
        public string? ConnectorType { get; set; }     // e.g., "Type2", "CCS2", "CHAdeMO"

        [BsonElement("maxKw")]
        public double? MaxKw { get; set; }             // e.g., 7.4, 22, 50
    }

    /// <summary>
    /// Represents an electric vehicle charging station entity.
    /// Each station can have multiple physical connectors (slots),
    /// each represented in the PhysicalSlots array.
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ChargingStation
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [Required, StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [BsonRepresentation(BsonType.String)]
        public ConnectorType Type { get; set; } = ConnectorType.AC;

        [Required, StringLength(200, MinimumLength = 5)]
        public string Location { get; set; } = string.Empty;

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        // Backward compatibility: Android app still reads availableSlots (int)
        [Range(0, 50)]
        public int AvailableSlots { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        // --- New: JSON-like array for per-connector states ---
        // Example document:
        // "physicalSlots": [
        //   { "number": 1, "isActive": true },
        //   { "number": 2, "isActive": false },
        //   { "number": 3, "isActive": true },
        //   { "number": 4, "isActive": true }
        // ]
        [BsonElement("physicalSlots")]
        [BsonSerializer(typeof(PhysicalSlotsFlexibleSerializer))]
        public List<StationPhysicalSlot> PhysicalSlots { get; set; } = new();

        // Computed helper properties (not persisted)
        [BsonIgnore]
        [JsonIgnore]
        public int ActiveSlotCount => PhysicalSlots.Count(s => s.IsActive);

        [BsonIgnore]
        [JsonIgnore]
        public int TotalSlotCount => PhysicalSlots.Count;
    }
}