using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Interfaces
{
    public interface IReservationRepository
    {
        Task<Reservation?> GetByIdAsync(string id);
        Task<IEnumerable<Reservation>> GetAllAsync();
        Task<IEnumerable<Reservation>> GetByOwnerNICAsync(string ownerNIC);
        Task<IEnumerable<Reservation>> GetByStationIdAsync(string stationId);
        Task<IEnumerable<Reservation>> GetBySlotIdAsync(string slotId);
        Task<Reservation?> CreateAsync(Reservation reservation);
        Task<Reservation?> UpdateAsync(string id, Reservation reservation);
        Task<bool> DeleteAsync(string id);
        Task<bool> ExistsActiveReservationForStationAsync(string stationId);
    }
}

