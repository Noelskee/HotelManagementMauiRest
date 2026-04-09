using SQLite;

namespace HotelMAUI.Models
{
    [Table("Rooms")]
    public class Room
    {
        [PrimaryKey, AutoIncrement]
        public int RoomId { get; set; }

        [NotNull]
        public string RoomNumber { get; set; } = "";

        [NotNull]
        public string Type { get; set; } = "Standard";

        [NotNull]
        public decimal Price3Hours { get; set; }

        [NotNull]
        public decimal Price12Hours { get; set; }

        [NotNull]
        public decimal Price24Hours { get; set; }

        [NotNull]
        public string Status { get; set; } = "Available";

        public string Description { get; set; } = "";
        public int Capacity { get; set; } = 2;
        public int Floor { get; set; } = 1;
        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        // Soft delete
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }

        // ── Computed display helpers (Alemar Bootstrap color scheme) ──
        [Ignore]
        public Color StatusColor => Status switch
        {
            "Available" => Color.FromArgb("#28a745"),
            "Occupied" => Color.FromArgb("#dc3545"),
            "Reserved" => Color.FromArgb("#17a2b8"),
            "Maintenance" => Color.FromArgb("#ffc107"),
            "Cleaning" => Color.FromArgb("#6c757d"),
            _ => Color.FromArgb("#6c757d")
        };

        [Ignore]
        public string StatusBadgeBg => Status switch
        {
            "Available" => "#d1e7dd",
            "Occupied" => "#f8d7da",
            "Reserved" => "#cff4fc",
            "Maintenance" => "#fff3cd",
            "Cleaning" => "#e2e3e5",
            _ => "#e2e3e5"
        };

        [Ignore]
        public string FloorCapacity => $"Floor {Floor}  ·  Capacity: {Capacity} pax";
    }
}
