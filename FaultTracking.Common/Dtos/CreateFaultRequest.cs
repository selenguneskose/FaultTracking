using System.ComponentModel.DataAnnotations;
using FaultTracking.Common.Enums;

namespace FaultTracking.Common.Dtos;

public class CreateFaultRequest
{
    [Required, StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Range(-90, 90)]
    public double Latitude { get; set; }

    [Range(-180, 180)]
    public double Longitude { get; set; }

    // Sadece operator/admin icin gecerli, vatandas gonderse bile yok sayilir
    public FaultPriority? Priority { get; set; }
    public int? EquipmentId { get; set; }
}
