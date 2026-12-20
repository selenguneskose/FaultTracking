using FaultTracking.Common.Enums;

namespace FaultTracking.Common.Entities;

public class Intervention
{
    public int Id { get; set; }
    public int FaultId { get; set; }
    public int TeamId { get; set; }
    public InterventionStatus Status { get; set; }
    public DateTime AssignedAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? Notes { get; set; }

    public Fault Fault { get; set; } = null!;
    public Team Team { get; set; } = null!;
}
