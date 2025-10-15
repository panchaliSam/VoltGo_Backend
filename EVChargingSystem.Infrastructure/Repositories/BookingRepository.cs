// ============================================================================
// File: BookingRepository.cs
// Description: MongoDB repository implementation for booking data persistence
// Author: EV Charging System Team
// Created: 2025
// ============================================================================

using EVChargingSystem.Application.Interfaces;
using EVChargingSystem.Domain.Entities;
using EVChargingSystem.Infrastructure.Persistence;
using MongoDB.Driver;

namespace EVChargingSystem.Infrastructure.Repositories
{
    /// <summary>
    /// MongoDB repository implementation for booking data operations
    /// </summary>
    public class BookingRepository : IBookingRepository
    {
        private readonly IMongoCollection<Booking> _bookings;

        /// <summary>
        /// Initializes a new instance of the BookingRepository class
        /// </summary>
        /// <param name="context">MongoDB context for database access</param>
        public BookingRepository(IMongoDatabase database)
        {
            _bookings = database.GetCollection<Booking>("Bookings");
        }

        /// <summary>
        /// Retrieves a booking by its unique identifier from MongoDB
        /// </summary>
        /// <param name="id">Booking ID</param>
        /// <returns>Booking object if found, null otherwise</returns>
        public async Task<Booking?> GetByIdAsync(string id) =>
            await _bookings.Find(b => b.Id == id).FirstOrDefaultAsync();

        /// <summary>
        /// Retrieves all bookings from MongoDB
        /// </summary>
        /// <returns>Collection of all bookings</returns>
        public async Task<IEnumerable<Booking>> GetAllAsync() =>
            await _bookings.Find(_ => true).ToListAsync();

        /// <summary>
        /// Retrieves all bookings for a specific EV owner from MongoDB
        /// </summary>
        /// <param name="nic">Owner's National Identity Card number</param>
        /// <returns>Collection of bookings for the specified owner</returns>
        public async Task<IEnumerable<Booking>> GetByOwnerNICAsync(string nic) =>
            await _bookings.Find(b => b.OwnerNIC == nic).ToListAsync();

        /// <summary>
        /// Retrieves all bookings for a specific charging station from MongoDB
        /// </summary>
        /// <param name="stationId">Station ID</param>
        /// <returns>Collection of bookings for the specified station</returns>
        public async Task<IEnumerable<Booking>> GetByStationIdAsync(string stationId) =>
            await _bookings.Find(b => b.StationId == stationId).ToListAsync();

        /// <summary>
        /// Inserts a new booking document into MongoDB
        /// </summary>
        /// <param name="booking">Booking object to insert</param>
        public async Task CreateAsync(Booking booking) =>
            await _bookings.InsertOneAsync(booking);

        /// <summary>
        /// Replaces an existing booking document in MongoDB
        /// </summary>
        /// <param name="id">Booking ID</param>
        /// <param name="booking">Updated booking object</param>
        public async Task UpdateAsync(string id, Booking booking) =>
            await _bookings.ReplaceOneAsync(b => b.Id == id, booking);

        /// <summary>
        /// Deletes a booking document from MongoDB
        /// </summary>
        /// <param name="id">Booking ID</param>
        public async Task DeleteAsync(string id) =>
            await _bookings.DeleteOneAsync(b => b.Id == id);
    }
}

