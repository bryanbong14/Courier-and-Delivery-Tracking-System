using System;
using System.Collections.Generic;

namespace CourierTrackingSystem.Models;

public partial class ParcelStatusUpdate
{
    public int UpdateId { get; set; }

    public int ParcelId { get; set; }

    public string Status { get; set; } = null!;

    public string? Location { get; set; }

    public string? Notes { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedByStaffId { get; set; }

    public virtual Parcel Parcel { get; set; } = null!;

    public virtual Staff? UpdatedByStaff { get; set; }
}
