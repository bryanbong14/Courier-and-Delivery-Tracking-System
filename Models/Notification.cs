using System;
using System.Collections.Generic;

namespace CourierTrackingSystem.Models;

public partial class Notification
{
    public int NotificationId { get; set; }

    public int ParcelId { get; set; }

    public string? ToEmail { get; set; }

    public string? Subject { get; set; }

    public string? Body { get; set; }

    public DateTime? SentAt { get; set; }

    public virtual Parcel Parcel { get; set; } = null!;
}
