// ============================================================================
// File: RequestModels.cs
// Description: Request models for API operations
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using System.ComponentModel.DataAnnotations;

namespace EVChargingSystem.API.Models
{
    /// <summary>
    /// Request model for NIC-based login
    /// </summary>
    public class LoginRequest
    {
        public string NIC { get; set; } = string.Empty;
    }

    /// <summary>
    /// Request model for user authentication
    /// </summary>
    public class UserLoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
    public class UpdateProfileRequest
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Phone { get; set; } = string.Empty;

        // Optional: when present, will be hashed into PasswordHash
        public string? Password { get; set; }

        public string? FullName { get; set; }
        public string? Address { get; set; }
    }
}

