// ============================================================================
// File: IOwnerService.cs
// Description: Interface defining EV owner management service operations
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Interfaces
{
    /// <summary>
    /// Service interface for EV owner management operations
    /// </summary>
    public interface IEVOwnerService
    {
        /// <summary>
        /// Retrieves all EV owners from the system
        /// </summary>
        /// <returns>Collection of all EV owners</returns>
        Task<IEnumerable<User>> GetAllAsync();
        
        /// <summary>
        /// Gets an EV owner by their National Identity Card number
        /// </summary>
        /// <param name="nic">National Identity Card number</param>
        /// <returns>User object if found, null otherwise</returns>
        Task<User?> GetByNicAsync(string nic);
        
        /// <summary>
        /// Creates a new EV owner
        /// </summary>
        /// <param name="owner">User object representing the EV owner</param>
        Task CreateAsync(User owner);
        
        /// <summary>
        /// Updates an existing EV owner's information
        /// </summary>
        /// <param name="nic">National Identity Card number</param>
        /// <param name="owner">Updated user object</param>
        Task UpdateAsync(string nic, User owner);
        
        /// <summary>
        /// Deletes an EV owner from the system
        /// </summary>
        /// <param name="nic">National Identity Card number</param>
        Task DeleteAsync(string nic);
        
        /// <summary>
        /// Deactivates an EV owner account
        /// </summary>
        /// <param name="nic">National Identity Card number</param>
        Task DeactivateAsync(string nic);
        
        /// <summary>
        /// Activates an EV owner account
        /// </summary>
        /// <param name="nic">National Identity Card number</param>
        Task ActivateAsync(string nic);
    }
}

