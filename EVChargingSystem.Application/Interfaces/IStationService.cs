using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Interfaces
{
    public interface IStationService
    {
        Task<IEnumerable<ChargingStation>> GetAllAsync();
        Task<ChargingStation?> GetByIdAsync(string id);
        Task CreateAsync(ChargingStation station);
        Task UpdateAsync(string id, ChargingStation station);
        Task DeleteAsync(string id);
        Task DeactivateAsync(string id);
    }
}

