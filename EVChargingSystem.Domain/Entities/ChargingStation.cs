using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EVChargingSystem.Domain.Entities
{
    public class ChargingStation
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;   // MongoDB ObjectId
        
        [Required]
        [StringLength(200, MinimumLength = 5)]
        public string Location { get; set; } = string.Empty;
        
        [Required]
        public string Type { get; set; } = "AC";         // AC or DC
        
        [Range(1, 50)]
        public int AvailableSlots { get; set; } = 0;     // Number of charging slots
        
        public int TotalSlots { get; set; } = 0;         // Total number of slots
        public bool IsActive { get; set; } = true;       // Station active status
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Description { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }
}
