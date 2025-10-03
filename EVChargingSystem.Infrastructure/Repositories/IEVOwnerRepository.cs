using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Infrastructure.Repositories
{
    public interface IEVOwnerRepository
    {
        Task<EVOwner?> GetByNicAsync(string nic);
        Task<IEnumerable<EVOwner>> GetAllAsync();
        Task CreateAsync(EVOwner owner);
        Task UpdateAsync(string nic, EVOwner owner);
        Task DeleteAsync(string nic);
    }
}
