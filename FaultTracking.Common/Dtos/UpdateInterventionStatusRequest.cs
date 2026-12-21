using System.ComponentModel.DataAnnotations;
using FaultTracking.Common.Enums;

namespace FaultTracking.Common.Dtos;

public class UpdateInterventionStatusRequest
{
    [EnumDataType(typeof(InterventionStatus))]
    public InterventionStatus Status { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }
}
