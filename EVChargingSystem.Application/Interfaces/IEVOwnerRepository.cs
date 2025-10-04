using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Interfaces
{
    public interface IEVOwnerRepository
    {
        Task<EVOwner?> GetByNicAsync(string nic);
        Task<IEnumerable<EVOwner>> GetAllAsync();
        Task CreateAsync(EVOwner owner);
        Task UpdateAsync(string nic, EVOwner owner);
        Task DeleteAsync(string nic);
    }
}
