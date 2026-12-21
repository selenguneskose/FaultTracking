using System.ComponentModel.DataAnnotations;

namespace FaultTracking.Common.Dtos;

public class CreateTeamRequest
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int LeaderUserId { get; set; }

    [Range(-90, 90)]
    public double? Latitude { get; set; }

    [Range(-180, 180)]
    public double? Longitude { get; set; }
}
