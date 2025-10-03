using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Infrastructure.Repositories
{
    public interface IStationRepository
    {
        Task<ChargingStation?> GetByIdAsync(string id);
        Task<IEnumerable<ChargingStation>> GetAllAsync();
        Task CreateAsync(ChargingStation station);
        Task UpdateAsync(string id, ChargingStation station);
        Task DeleteAsync(string id);
    }
}
