using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EVChargingSystem.Domain.Entities
{
    public class ChargingStation
    {
        public string Id { get; set; } = string.Empty;   // MongoDB ObjectId
        public string Location { get; set; } = string.Empty;
        public string Type { get; set; } = "AC";         // AC or DC
        public int AvailableSlots { get; set; } = 0;     // Number of charging slots
        public bool IsActive { get; set; } = true;       // Station active status
    }
}
