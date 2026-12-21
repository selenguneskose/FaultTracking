namespace FaultTracking.Common.Dtos;

public class OpenFaultDto
{
    public int FaultId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? EquipmentCode { get; set; }
    public int? TeamId { get; set; }
    public string? TeamName { get; set; }
    public string? InterventionStatus { get; set; }
}
