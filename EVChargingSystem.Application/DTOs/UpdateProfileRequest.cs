// EVChargingSystem.Application.DTOs/UpdateProfileRequest.cs
using System.ComponentModel.DataAnnotations;

namespace EVChargingSystem.Application.DTOs
{
    public class UpdateProfileRequest
    {
        [EmailAddress]
        public string? Email { get; set; }

        public string? Phone { get; set; }

        // If provided & non-empty → will be hashed into PasswordHash
        public string? Password { get; set; }

        public string? FullName { get; set; }
        public string? Address { get; set; }
    }
}