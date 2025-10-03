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
    public class StationService : IStationService
    {
        private readonly IStationRepository _repo;
        private readonly IBookingRepository _bookingRepo;

        public StationService(IStationRepository repo, IBookingRepository bookingRepo)
        {
            _repo = repo;
            _bookingRepo = bookingRepo;
        }

        public async Task<IEnumerable<ChargingStation>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<ChargingStation?> GetByIdAsync(string id) => await _repo.GetByIdAsync(id);

        public async Task CreateAsync(ChargingStation station) => await _repo.CreateAsync(station);

        public async Task UpdateAsync(string id, ChargingStation station) => await _repo.UpdateAsync(id, station);

        public async Task DeleteAsync(string id) => await _repo.DeleteAsync(id);

        public async Task DeactivateAsync(string id)
        {
            var activeBookings = await _bookingRepo.GetAllAsync();
            if (activeBookings.Any(b => b.StationId == id && b.ReservationDate > DateTime.UtcNow))
                throw new InvalidOperationException("Cannot deactivate station with active bookings.");

            var station = await _repo.GetByIdAsync(id);
            if (station == null) throw new KeyNotFoundException("Station not found");

            station.IsActive = false;
            await _repo.UpdateAsync(id, station);
        }
    }
}

