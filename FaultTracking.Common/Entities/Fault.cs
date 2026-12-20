using FaultTracking.Common.Enums;

namespace FaultTracking.Common.Entities;

public class Fault
{
    public int Id { get; set; }
    public int? EquipmentId { get; set; }
    public int ReportedByUserId { get; set; }
    public string Description { get; set; } = string.Empty;
    public FaultPriority Priority { get; set; }
    public FaultStatus Status { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }

    public Equipment? Equipment { get; set; }
    public User ReportedBy { get; set; } = null!;
    public ICollection<Intervention> Interventions { get; set; } = new List<Intervention>();
}
