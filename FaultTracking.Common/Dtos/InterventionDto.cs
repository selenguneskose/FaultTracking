namespace FaultTracking.Common.Dtos;

public class InterventionDto
{
    public int Id { get; set; }
    public int FaultId { get; set; }
    public string FaultDescription { get; set; } = string.Empty;
    public double FaultLatitude { get; set; }
    public double FaultLongitude { get; set; }
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime AssignedAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? Notes { get; set; }
}
