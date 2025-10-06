using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Interfaces
{
    public interface IEVOwnerService
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User?> GetByNicAsync(string nic);
        Task CreateAsync(User owner);
        Task UpdateAsync(string nic, User owner);
        Task DeleteAsync(string nic);
        Task DeactivateAsync(string nic);
        Task ActivateAsync(string nic);
    }
}

