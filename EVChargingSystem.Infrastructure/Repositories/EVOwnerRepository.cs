using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EVChargingSystem.Domain.Entities;
using EVChargingSystem.Infrastructure.Persistence;
using MongoDB.Driver;

namespace EVChargingSystem.Infrastructure.Repositories
{
    public class EVOwnerRepository : IEVOwnerRepository
    {
        private readonly IMongoCollection<EVOwner> _owners;

        public EVOwnerRepository(MongoDbContext context)
        {
            _owners = context.Owners;
        }

        public async Task<EVOwner?> GetByNicAsync(string nic) =>
            await _owners.Find(o => o.NIC == nic).FirstOrDefaultAsync();

        public async Task<IEnumerable<EVOwner>> GetAllAsync() =>
            await _owners.Find(_ => true).ToListAsync();

        public async Task CreateAsync(EVOwner owner) =>
            await _owners.InsertOneAsync(owner);

        public async Task UpdateAsync(string nic, EVOwner owner) =>
            await _owners.ReplaceOneAsync(o => o.NIC == nic, owner);

        public async Task DeleteAsync(string nic) =>
            await _owners.DeleteOneAsync(o => o.NIC == nic);
    }
}

