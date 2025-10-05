using EVChargingSystem.Domain.Entities;

namespace EVChargingSystem.Application.Interfaces
{
    public interface IUserService
    {
        Task<User?> AuthenticateAsync(string email, string password);
        Task RegisterAsync(User user);
        Task<IEnumerable<User>> GetAllAsync();
        Task<User?> GetByIdAsync(string id);
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByNICAsync(string nic);
        Task UpdateAsync(string id, User user);
        Task DeleteAsync(string id);
        Task DeactivateAsync(string id);
    }
}

