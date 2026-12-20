using FaultTracking.Common.Enums;

namespace FaultTracking.Common.Entities;

public class Team
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public TeamStatus Status { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public int LeaderUserId { get; set; }

    public User Leader { get; set; } = null!;
    public ICollection<Intervention> Interventions { get; set; } = new List<Intervention>();
}
