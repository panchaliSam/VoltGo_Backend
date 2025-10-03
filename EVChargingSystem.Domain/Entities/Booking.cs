using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EVChargingSystem.Domain.Entities
{
    public class Booking
    {
        public string Id { get; set; } = string.Empty;       // MongoDB ObjectId
        public string OwnerNIC { get; set; } = string.Empty; // Link to EV Owner
        public string StationId { get; set; } = string.Empty; // Link to Charging Station
        public DateTime ReservationDate { get; set; }        // Booking date & time
    }
}
