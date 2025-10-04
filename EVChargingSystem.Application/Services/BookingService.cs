using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;
using System.Text.Json;

namespace EVChargingSystem.Application.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _repo;
        private readonly IStationRepository _stationRepo;
        private readonly IEVOwnerRepository _ownerRepo;

        public BookingService(IBookingRepository repo, IStationRepository stationRepo, IEVOwnerRepository ownerRepo)
        {
            _repo = repo;
            _stationRepo = stationRepo;
            _ownerRepo = ownerRepo;
        }

        public async Task<IEnumerable<Booking>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<Booking?> GetByIdAsync(string id) => await _repo.GetByIdAsync(id);

        public async Task<IEnumerable<Booking>> GetByOwnerNICAsync(string nic) => 
            await _repo.GetByOwnerNICAsync(nic);

        public async Task<IEnumerable<Booking>> GetByStationIdAsync(string stationId) => 
            await _repo.GetByStationIdAsync(stationId);

        public async Task CreateAsync(Booking booking)
        {
            // Validate reservation date (within 7 days)
            if ((booking.ReservationDate - DateTime.UtcNow).TotalDays > 7)
                throw new InvalidOperationException("Reservations allowed only within 7 days.");

            // Validate that the station exists and is active
            var station = await _stationRepo.GetByIdAsync(booking.StationId);
            if (station == null || !station.IsActive)
                throw new InvalidOperationException("Station not found or inactive.");

            // Validate that the owner exists and is active
            var owner = await _ownerRepo.GetByNicAsync(booking.OwnerNIC);
            if (owner == null || !owner.IsActive)
                throw new InvalidOperationException("EV Owner not found or inactive.");

            // Check if station has available slots
            var existingBookings = await _repo.GetByStationIdAsync(booking.StationId);
            var bookingsOnDate = existingBookings.Count(b => 
                b.ReservationDate.Date == booking.ReservationDate.Date && 
                b.Status != "Cancelled");

            if (bookingsOnDate >= station.AvailableSlots)
                throw new InvalidOperationException("No available slots for the selected date.");

            // Generate QR code
            booking.QRCode = GenerateQRCode(booking);

            await _repo.CreateAsync(booking);
        }

        public async Task UpdateAsync(string id, Booking booking)
        {
            var existingBooking = await _repo.GetByIdAsync(id);
            if (existingBooking == null) throw new KeyNotFoundException("Booking not found");

            if ((booking.ReservationDate - DateTime.UtcNow).TotalHours < 12)
                throw new InvalidOperationException("Update must be at least 12 hours before reservation.");

            booking.QRCode = existingBooking.QRCode; // Keep existing QR code
            await _repo.UpdateAsync(id, booking);
        }

        public async Task CancelAsync(string id)
        {
            var booking = await _repo.GetByIdAsync(id);
            if (booking == null) throw new KeyNotFoundException("Booking not found");

            if ((booking.ReservationDate - DateTime.UtcNow).TotalHours < 12)
                throw new InvalidOperationException("Cancel must be at least 12 hours before reservation.");

            booking.Status = "Cancelled";
            await _repo.UpdateAsync(id, booking);
        }

        public async Task ConfirmAsync(string id)
        {
            var booking = await _repo.GetByIdAsync(id);
            if (booking == null) throw new KeyNotFoundException("Booking not found");

            booking.Status = "Confirmed";
            booking.ConfirmedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(id, booking);
        }

        public async Task CompleteAsync(string id)
        {
            var booking = await _repo.GetByIdAsync(id);
            if (booking == null) throw new KeyNotFoundException("Booking not found");

            booking.Status = "Completed";
            booking.CompletedAt = DateTime.UtcNow;
            await _repo.UpdateAsync(id, booking);
        }

        private string GenerateQRCode(Booking booking)
        {
            var qrData = new
            {
                BookingId = booking.Id,
                OwnerNIC = booking.OwnerNIC,
                StationId = booking.StationId,
                ReservationDate = booking.ReservationDate,
                Status = booking.Status
            };
            return JsonSerializer.Serialize(qrData);
        }
    }
}
