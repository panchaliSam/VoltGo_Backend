// ============================================================================
// File: User.cs
// Description: Domain entity representing a system user (EV Owner, Station Operator, Back Office)
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace EVChargingSystem.Domain.Entities
{
    /// <summary>
    /// Represents a user entity with role-based properties
    /// </summary>
    [BsonIgnoreExtraElements]
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        public string? Username { get; set; } = string.Empty;
        
        [Required]
        public string Phone { get; set; } = string.Empty;
        
        [JsonIgnore]
        public string PasswordHash { get; set; } = string.Empty;
        
        [Required]
        public string Password { get; set; } = string.Empty;
        
        [Required]
        public string Role { get; set; } = "EVOwner"; // BackOffice, StationOperator, EVOwner
        
        public bool IsActive { get; set; } = true;
        
        // EV Owner specific fields (only used when Role = "EVOwner")
        public string? NIC { get; set; } = string.Empty;
        public string? FullName { get; set; } = string.Empty;
        public string? Address { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }
    }
}
