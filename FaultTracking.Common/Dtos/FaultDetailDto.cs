namespace FaultTracking.Common.Dtos;

// Sadece personelin gordugu ayrintili hali
public class FaultDetailDto : FaultMapDto
{
    public int? EquipmentId { get; set; }
    public int ReportedByUserId { get; set; }
    public string ReportedByName { get; set; } = string.Empty;
    public DateTime? ResolvedAt { get; set; }
}
