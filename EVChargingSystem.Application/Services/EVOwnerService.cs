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
    public class EVOwnerService : IEVOwnerService
    {
        private readonly IEVOwnerRepository _repo;

        public EVOwnerService(IEVOwnerRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<EVOwner>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<EVOwner?> GetByNicAsync(string nic) => await _repo.GetByNicAsync(nic);

        public async Task CreateAsync(EVOwner owner) => await _repo.CreateAsync(owner);

        public async Task UpdateAsync(string nic, EVOwner owner) => await _repo.UpdateAsync(nic, owner);

        public async Task DeleteAsync(string nic) => await _repo.DeleteAsync(nic);

        public async Task DeactivateAsync(string nic)
        {
            var owner = await _repo.GetByNicAsync(nic);
            if (owner == null) throw new KeyNotFoundException("Owner not found");

            owner.IsActive = false;
            await _repo.UpdateAsync(nic, owner);
        }

        public async Task ActivateAsync(string nic)
        {
            var owner = await _repo.GetByNicAsync(nic);
            if (owner == null) throw new KeyNotFoundException("Owner not found");

            owner.IsActive = true;
            await _repo.UpdateAsync(nic, owner);
        }
    }
}

