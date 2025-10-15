// ============================================================================
// File: JwtTokenGenerator.cs
// Description: Utility class for generating JWT authentication tokens
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EVChargingSystem.Domain.Enums;
using Microsoft.IdentityModel.Tokens;

namespace EVChargingSystem.Infrastructure.Security
{
    /// <summary>
    /// Utility class for generating JWT tokens for user authentication
    /// </summary>
    public class JwtTokenGenerator
    {
        private readonly string _key;
        
        /// <summary>
        /// Initializes a new instance of the JwtTokenGenerator class
        /// </summary>
        /// <param name="key">Secret key used for token signing</param>
        public JwtTokenGenerator(string key) => _key = key;

        /// <summary>
        /// Generates a JWT token for a user with their username, role, and NIC number
        /// </summary>
        /// <param name="username">User's username</param>
        /// <param name="role">User's role</param>
        /// <param name="nic">User's NIC number</param>
        /// <returns>JWT token string valid for 24 hours</returns>
        public string GenerateToken(string userId, RoleType role, string? nic)
        {
            var claims = new[]
            {
                new Claim("UserId", userId),
                new Claim("Role", role.ToString()),
                new Claim("NIC", nic ?? string.Empty),
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "EVChargingSystem",
                audience: "EVChargingSystemUsers",
                claims: claims,
                expires: DateTime.UtcNow.AddHours(24),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

