using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Interfaces
{
    public interface IReservationService
    {
        Task<Reservation?> GetByIdAsync(string id);
        Task<IEnumerable<Reservation>> GetAllAsync();
        Task<IEnumerable<Reservation>> GetByOwnerNICAsync(string ownerNIC);
        Task<IEnumerable<Reservation>> GetByStationIdAsync(string stationId);
        Task<Reservation?> CreateAsync(Reservation reservation);
        Task<Reservation?> UpdateAsync(string id, Reservation reservation);
        Task<bool> DeleteAsync(string id);
        Task<bool> ApproveAsync(string id);
        Task<bool> CancelAsync(string id);
        Task<bool> CompleteAsync(string id);
        Task<bool> CanStationBeDeactivatedAsync(string stationId);
    }
}

