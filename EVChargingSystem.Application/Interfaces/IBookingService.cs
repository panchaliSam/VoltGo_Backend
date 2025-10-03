using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Interfaces
{
    public interface IBookingService
    {
        Task<IEnumerable<Booking>> GetAllAsync();
        Task<Booking?> GetByIdAsync(string id);
        Task CreateAsync(Booking booking);
        Task UpdateAsync(string id, Booking booking);
        Task CancelAsync(string id);
    }
}
