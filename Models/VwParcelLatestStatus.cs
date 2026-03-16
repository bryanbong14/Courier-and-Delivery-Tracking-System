using System;
using System.Collections.Generic;

namespace CourierTrackingSystem.Models;

public partial class VwParcelLatestStatus
{
    public int ParcelId { get; set; }

    public string TrackingNumber { get; set; } = null!;

    public string? CurrentStatus { get; set; }

    public string? LastStatus { get; set; }

    public string? Location { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
