namespace FaultTracking.Common.Dtos;

public class NearestTeamDto
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public double DistanceKm { get; set; }
}
