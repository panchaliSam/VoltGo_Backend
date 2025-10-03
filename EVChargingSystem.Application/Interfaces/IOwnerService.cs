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
        Task<IEnumerable<EVOwner>> GetAllAsync();
        Task<EVOwner?> GetByNicAsync(string nic);
        Task CreateAsync(EVOwner owner);
        Task UpdateAsync(string nic, EVOwner owner);
        Task DeleteAsync(string nic);
        Task DeactivateAsync(string nic);
        Task ActivateAsync(string nic);
    }
}

