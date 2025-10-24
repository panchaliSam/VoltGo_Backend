namespace EVChargingSystem.Application.DTOs;

public class StationDto
{
        
    public class StationDetailsUpdateDto
    {
        public string? Name { get; set; }
        public string? Address { get; set; }
        public bool? IsActive { get; set; } // optional toggle (use Deactivate endpoint for rules)
        public int? PhysicalSlots { get; set; } // total physical connectors at site
        public int? AvailableSlots { get; set; } // operational slots (<= PhysicalSlots)
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Notes { get; set; }
    }

    /// <summary>
    /// Default open/close window, with optional per-date overrides
    /// Times are UTC ("HH:mm") for simplicity.
    /// </summary>
    public class StationScheduleUpsertDto
    {
        // e.g., "08:00" - "20:00"
        public string DefaultOpenTime { get; set; } = "08:00";
        public string DefaultCloseTime { get; set; } = "20:00";

        /// <summary> Dates closed entirely (UTC date string "yyyy-MM-dd"). </summary>
        public List<string>? ClosedDates { get; set; }

        /// <summary>
        /// Per-date window overrides (date -> { open, close })
        /// </summary>
        public List<ScheduleOverride>? Overrides { get; set; }
    }

    public class ScheduleOverride
    {
        public string Date { get; set; } = ""; // "yyyy-MM-dd"
        public string OpenTime { get; set; } = "08:00";
        public string CloseTime { get; set; } = "20:00";
    }

    /// <summary>
    /// Per-date capacity overrides (e.g., maintenance reduces slots).
    /// </summary>
    public class StationCapacityUpsertDto
    {
        /// <summary> Map of date -> availableSlots </summary>
        public List<CapacityOverride> Overrides { get; set; } = new();
    }

    public class CapacityOverride
    {
        public string Date { get; set; } = ""; // "yyyy-MM-dd"
        public int AvailableSlots { get; set; }
    }

    /// <summary>
    /// Block or unblock a physical slot for a time range (UTC).
    /// </summary>
    public class SlotBlockRequest
    {
        public int PhysicalSlotNumber { get; set; } // 1..N
        public DateTime StartTimeUtc { get; set; }
        public DateTime EndTimeUtc { get; set; }
        public bool Block { get; set; } = true; // true = block, false = remove block
        public string? Reason { get; set; } // maintenance, fault, etc.
    }
}