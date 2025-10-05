using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Interfaces
{
    public interface ISlotRepository
    {
        Task<Slot?> GetByIdAsync(string id);
        Task<IEnumerable<Slot>> GetAllAsync();
        Task<IEnumerable<Slot>> GetByStationIdAsync(string stationId);
        Task<IEnumerable<Slot>> GetAvailableSlotsAsync(string stationId, DateTime startTime, DateTime endTime);
        Task<Slot?> CreateAsync(Slot slot);
        Task<Slot?> UpdateAsync(string id, Slot slot);
        Task<bool> DeleteAsync(string id);
    }
}

