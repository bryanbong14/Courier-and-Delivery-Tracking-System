using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CourierTrackingSystem.Models;

public partial class Parcel
{
    public int ParcelId { get; set; }

    public string TrackingNumber { get; set; } = string.Empty;

    public string SenderName { get; set; } = string.Empty;

    public string? SenderAddress { get; set; }

    public string? SenderEmail { get; set; }
    public string? ReceiverCity { get; set; }
    public string? ReceiverPhone { get; set; }
    public string? Description { get; set; }

    public int? CreatedByStaffId { get; set; }

    public Staff? CreatedByStaff { get; set; }

    public string ReceiverName { get; set; } = string.Empty;

    public string? ReceiverAddress { get; set; }

    public string? ReceiverEmail { get; set; }

    [Required]
    [Range(0.1, double.MaxValue, ErrorMessage = "Weight must be positive")]
    public decimal? Weight { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public string? CurrentStatus { get; set; }

    public int? CustomerId { get; set; }

    public Customer? Customer { get; set; }

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<ParcelStatusUpdate> ParcelStatusUpdates { get; set; } = new List<ParcelStatusUpdate>();
}
