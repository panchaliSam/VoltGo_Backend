using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Interfaces
{
    public interface IBookingRepository
    {
        Task<Booking?> GetByIdAsync(string id);
        Task<IEnumerable<Booking>> GetAllAsync();
        Task<IEnumerable<Booking>> GetByOwnerNICAsync(string nic);
        Task<IEnumerable<Booking>> GetByStationIdAsync(string stationId);
        Task CreateAsync(Booking booking);
        Task UpdateAsync(string id, Booking booking);
        Task DeleteAsync(string id);
    }
}


