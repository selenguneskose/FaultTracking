namespace FaultTracking.Common.Dtos;

public class TeamDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public int LeaderUserId { get; set; }
    public string LeaderName { get; set; } = string.Empty;
}
