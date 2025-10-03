using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;
using EVChargingSystem.Infrastructure.Repositories;

namespace EVChargingSystem.Application.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _repo;

        public BookingService(IBookingRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Booking>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<Booking?> GetByIdAsync(string id) => await _repo.GetByIdAsync(id);

        public async Task CreateAsync(Booking booking)
        {
            if ((booking.ReservationDate - DateTime.UtcNow).TotalDays > 7)
                throw new InvalidOperationException("Reservations allowed only within 7 days.");

            await _repo.CreateAsync(booking);
        }

        public async Task UpdateAsync(string id, Booking booking)
        {
            if ((booking.ReservationDate - DateTime.UtcNow).TotalHours < 12)
                throw new InvalidOperationException("Update must be at least 12 hours before reservation.");

            await _repo.UpdateAsync(id, booking);
        }

        public async Task CancelAsync(string id)
        {
            var booking = await _repo.GetByIdAsync(id);
            if (booking == null) throw new KeyNotFoundException("Booking not found");

            if ((booking.ReservationDate - DateTime.UtcNow).TotalHours < 12)
                throw new InvalidOperationException("Cancel must be at least 12 hours before reservation.");

            await _repo.DeleteAsync(id);
        }
    }
}
