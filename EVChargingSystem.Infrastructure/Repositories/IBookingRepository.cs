using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Infrastructure.Repositories
{
    public interface IBookingRepository
    {
        Task<Booking?> GetByIdAsync(string id);
        Task<IEnumerable<Booking>> GetAllAsync();
        Task CreateAsync(Booking booking);
        Task UpdateAsync(string id, Booking booking);
        Task DeleteAsync(string id);
    }
}
