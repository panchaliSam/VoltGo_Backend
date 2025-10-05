using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;
using BCrypt.Net;

namespace EVChargingSystem.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<User?> AuthenticateAsync(string email, string password)
        {
            var user = await _repo.GetByEmailAsync(email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)) 
                return null;
            return user;
        }


        public async Task RegisterAsync(User user)
        {
            // Hash the password before storing
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.Password);
            await _repo.CreateAsync(user);
        }

        public async Task<IEnumerable<User>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<User?> GetByIdAsync(string id) => await _repo.GetByIdAsync(id);
        
        public async Task<User?> GetByEmailAsync(string email) => await _repo.GetByEmailAsync(email);
        
        public async Task<User?> GetByNICAsync(string nic) => await _repo.GetByNICAsync(nic);

        public async Task UpdateAsync(string id, User user)
        {
            // If password is being updated, hash it
            if (!string.IsNullOrEmpty(user.Password) && !user.Password.StartsWith("$2"))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.Password);
            }
            await _repo.UpdateAsync(id, user);
        }

        public async Task DeleteAsync(string id) => await _repo.DeleteAsync(id);

        public async Task DeactivateAsync(string id)
        {
            var user = await _repo.GetByIdAsync(id);
            if (user != null)
            {
                user.IsActive = false;
                await _repo.UpdateAsync(user.Id, user);
            }
        }
    }
}
