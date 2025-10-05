using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly ISlotRepository _slotRepository;

        public ReservationService(IReservationRepository reservationRepository, ISlotRepository slotRepository)
        {
            _reservationRepository = reservationRepository;
            _slotRepository = slotRepository;
        }

        public async Task<Reservation?> GetByIdAsync(string id) =>
            await _reservationRepository.GetByIdAsync(id);

        public async Task<IEnumerable<Reservation>> GetAllAsync() =>
            await _reservationRepository.GetAllAsync();

        public async Task<IEnumerable<Reservation>> GetByOwnerNICAsync(string ownerNIC) =>
            await _reservationRepository.GetByOwnerNICAsync(ownerNIC);

        public async Task<IEnumerable<Reservation>> GetByStationIdAsync(string stationId) =>
            await _reservationRepository.GetByStationIdAsync(stationId);

        public async Task<Reservation?> CreateAsync(Reservation reservation)
        {
            // Business rule: Reservation date must be within 7 days from booking date
            if (!reservation.IsWithin7Days)
            {
                throw new InvalidOperationException("Reservation date must be within 7 days from booking date");
            }

            // Check if slot is available
            var slot = await _slotRepository.GetByIdAsync(reservation.SlotId);
            if (slot == null || !slot.IsAvailable)
            {
                throw new InvalidOperationException("Selected slot is not available");
            }

            // Create reservation
            var createdReservation = await _reservationRepository.CreateAsync(reservation);
            
            // Mark slot as unavailable
            if (createdReservation != null)
            {
                slot.IsAvailable = false;
                await _slotRepository.UpdateAsync(slot.Id, slot);
            }

            return createdReservation;
        }

        public async Task<Reservation?> UpdateAsync(string id, Reservation reservation)
        {
            var existingReservation = await _reservationRepository.GetByIdAsync(id);
            if (existingReservation == null)
                return null;

            // Business rule: Updates allowed only ≥12 hours before reservation
            if (!existingReservation.CanBeModified)
            {
                throw new InvalidOperationException("Reservation cannot be modified less than 12 hours before the reservation time");
            }

            return await _reservationRepository.UpdateAsync(id, reservation);
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var reservation = await _reservationRepository.GetByIdAsync(id);
            if (reservation == null)
                return false;

            // Business rule: Cancellations allowed only ≥12 hours before reservation
            if (!reservation.CanBeCanceled)
            {
                throw new InvalidOperationException("Reservation cannot be canceled less than 12 hours before the reservation time");
            }

            // Free up the slot
            var slot = await _slotRepository.GetByIdAsync(reservation.SlotId);
            if (slot != null)
            {
                slot.IsAvailable = true;
                await _slotRepository.UpdateAsync(slot.Id, slot);
            }

            return await _reservationRepository.DeleteAsync(id);
        }

        public async Task<bool> ApproveAsync(string id)
        {
            var reservation = await _reservationRepository.GetByIdAsync(id);
            if (reservation == null)
                return false;

            reservation.Status = "Approved";
            var result = await _reservationRepository.UpdateAsync(id, reservation);
            return result != null;
        }

        public async Task<bool> CancelAsync(string id)
        {
            var reservation = await _reservationRepository.GetByIdAsync(id);
            if (reservation == null)
                return false;

            if (!reservation.CanBeCanceled)
            {
                throw new InvalidOperationException("Reservation cannot be canceled less than 12 hours before the reservation time");
            }

            reservation.Status = "Canceled";
            
            // Free up the slot
            var slot = await _slotRepository.GetByIdAsync(reservation.SlotId);
            if (slot != null)
            {
                slot.IsAvailable = true;
                await _slotRepository.UpdateAsync(slot.Id, slot);
            }

            var result = await _reservationRepository.UpdateAsync(id, reservation);
            return result != null;
        }

        public async Task<bool> CompleteAsync(string id)
        {
            var reservation = await _reservationRepository.GetByIdAsync(id);
            if (reservation == null)
                return false;

            reservation.Status = "Completed";
            var result = await _reservationRepository.UpdateAsync(id, reservation);
            return result != null;
        }

        public async Task<bool> CanStationBeDeactivatedAsync(string stationId)
        {
            return !await _reservationRepository.ExistsActiveReservationForStationAsync(stationId);
        }
    }
}

