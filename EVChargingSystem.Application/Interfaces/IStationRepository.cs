using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Interfaces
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
