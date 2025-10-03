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
    public class StationRepository : IStationRepository
    {
        private readonly IMongoCollection<ChargingStation> _stations;

        public StationRepository(MongoDbContext context)
        {
            _stations = context.Stations;
        }

        public async Task<ChargingStation?> GetByIdAsync(string id) =>
            await _stations.Find(s => s.Id == id).FirstOrDefaultAsync();

        public async Task<IEnumerable<ChargingStation>> GetAllAsync() =>
            await _stations.Find(_ => true).ToListAsync();

        public async Task CreateAsync(ChargingStation station) =>
            await _stations.InsertOneAsync(station);

        public async Task UpdateAsync(string id, ChargingStation station) =>
            await _stations.ReplaceOneAsync(s => s.Id == id, station);

        public async Task DeleteAsync(string id) =>
            await _stations.DeleteOneAsync(s => s.Id == id);
    }
}

