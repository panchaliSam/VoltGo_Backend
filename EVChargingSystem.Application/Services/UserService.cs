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
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            var user = await _repo.GetByUsernameAsync(username);
            if (user == null || user.PasswordHash != password) return null;
            return user;
        }

        public async Task RegisterAsync(User user) => await _repo.CreateAsync(user);

        public async Task<IEnumerable<User>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<User?> GetByIdAsync(string id) => await _repo.GetByIdAsync(id);

        public async Task UpdateAsync(string id, User user) => await _repo.UpdateAsync(id, user);

        public async Task DeleteAsync(string id) => await _repo.DeleteAsync(id);
    }
}
