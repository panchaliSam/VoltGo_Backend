using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Interfaces
{
    public interface IBookingService
    {
        Task<IEnumerable<Booking>> GetAllAsync();
        Task<Booking?> GetByIdAsync(string id);
        Task<IEnumerable<Booking>> GetByOwnerNICAsync(string nic);
        Task<IEnumerable<Booking>> GetByStationIdAsync(string stationId);
        Task CreateAsync(Booking booking);
        Task UpdateAsync(string id, Booking booking);
        Task CancelAsync(string id);
        Task ConfirmAsync(string id);
        Task CompleteAsync(string id);
    }
}
