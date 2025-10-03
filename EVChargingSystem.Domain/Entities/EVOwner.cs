using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EVChargingSystem.Domain.Entities
{
    public class EVOwner
    {
        public string NIC { get; set; } = string.Empty;  // National ID = Primary Key
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;       // Activation/deactivation
    }
}
