namespace FaultTracking.Common.Entities;

// fn_nearest_available_teams fonksiyonunun dondurdugu bir satir
public class NearestTeamResult
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public double DistanceKm { get; set; }
}
