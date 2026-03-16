namespace CourierTrackingSystem.Models
{
    public partial class Staff
    {
        public int StaffId { get; set; }

        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string PasswordHash { get; set; } = null!;

        public int RoleId { get; set; }

        public bool IsActive { get; set; }

        public DateTime? CreatedAt { get; set; }

        // Staff who updates parcel status
        public virtual ICollection<ParcelStatusUpdate> ParcelStatusUpdates { get; set; } = new List<ParcelStatusUpdate>();

        // Staff who creates parcels
        public virtual ICollection<Parcel> CreatedParcels { get; set; } = new List<Parcel>();

        public virtual Role Role { get; set; } = null!;
    }
}
