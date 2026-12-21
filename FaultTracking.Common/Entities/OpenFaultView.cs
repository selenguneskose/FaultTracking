using FaultTracking.Common.Enums;

namespace FaultTracking.Common.Entities;

// vw_open_faults gorunumunun bir satiri (tablo degil, sadece okunur)
public class OpenFaultView
{
    public int FaultId { get; set; }
    public string Description { get; set; } = string.Empty;
    public FaultPriority Priority { get; set; }
    public FaultStatus Status { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? EquipmentCode { get; set; }
    public int? TeamId { get; set; }
    public string? TeamName { get; set; }
    public InterventionStatus? CurrentInterventionStatus { get; set; }
}
