// ============================================================================
// File: RequestModels.cs
// Description: Request models for API operations
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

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
}

