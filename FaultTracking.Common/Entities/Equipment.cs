using FaultTracking.Common.Enums;

namespace FaultTracking.Common.Entities;

public class Equipment
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public EquipmentType Type { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public ICollection<Fault> Faults { get; set; } = new List<Fault>();
}
