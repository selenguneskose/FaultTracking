using System.ComponentModel.DataAnnotations;

namespace FaultTracking.Common.Dtos;

public class AssignTeamRequest
{
    [Range(1, int.MaxValue)]
    public int FaultId { get; set; }

    [Range(1, int.MaxValue)]
    public int TeamId { get; set; }
}
