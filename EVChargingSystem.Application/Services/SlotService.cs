using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Services
{
    public class SlotService : ISlotService
    {
        private readonly ISlotRepository _slotRepository;

        public SlotService(ISlotRepository slotRepository)
        {
            _slotRepository = slotRepository;
        }

        public async Task<Slot?> GetByIdAsync(string id) =>
            await _slotRepository.GetByIdAsync(id);

        public async Task<IEnumerable<Slot>> GetAllAsync() =>
            await _slotRepository.GetAllAsync();

        public async Task<IEnumerable<Slot>> GetByStationIdAsync(string stationId) =>
            await _slotRepository.GetByStationIdAsync(stationId);

        public async Task<IEnumerable<Slot>> GetAvailableSlotsAsync(string stationId, DateTime startTime, DateTime endTime) =>
            await _slotRepository.GetAvailableSlotsAsync(stationId, startTime, endTime);

        public async Task<Slot?> CreateAsync(Slot slot)
        {
            // Validate slot times
            if (slot.StartTime >= slot.EndTime)
            {
                throw new InvalidOperationException("Start time must be before end time");
            }

            if (slot.StartTime <= DateTime.UtcNow)
            {
                throw new InvalidOperationException("Slot cannot be created for past times");
            }

            return await _slotRepository.CreateAsync(slot);
        }

        public async Task<Slot?> UpdateAsync(string id, Slot slot)
        {
            // Validate slot times
            if (slot.StartTime >= slot.EndTime)
            {
                throw new InvalidOperationException("Start time must be before end time");
            }

            return await _slotRepository.UpdateAsync(id, slot);
        }

        public async Task<bool> DeleteAsync(string id)
        {
            // Check if slot has active reservations
            // This would require checking reservations, but for now we'll allow deletion
            return await _slotRepository.DeleteAsync(id);
        }
    }
}

