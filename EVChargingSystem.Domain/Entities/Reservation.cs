using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EVChargingSystem.Domain.Entities
{
    public class Reservation
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;
        
        [Required]
        public string OwnerNIC { get; set; } = string.Empty; // Reference to EVOwner
        
        [Required]
        public string StationId { get; set; } = string.Empty; // Reference to ChargingStation
        
        [Required]
        public string SlotId { get; set; } = string.Empty; // Reference to Slot
        
        [Required]
        public string Status { get; set; } = "Pending"; // Pending, Approved, Canceled, Completed
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Business rule validations
        public bool CanBeModified => Status == "Pending" && 
            DateTime.UtcNow.AddHours(12) < CreatedAt;
        
        public bool CanBeCanceled => Status == "Pending" && 
            DateTime.UtcNow.AddHours(12) < CreatedAt;
        
        public bool IsWithin7Days => CreatedAt.AddDays(7) >= DateTime.UtcNow;
    }
}

