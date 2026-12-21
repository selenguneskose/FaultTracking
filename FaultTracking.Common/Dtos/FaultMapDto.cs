namespace FaultTracking.Common.Dtos;

// Haritada herkese gorunen bilgiler (bildirimi yapanin kimligi YOK)
public class FaultMapDto
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string? EquipmentCode { get; set; }
    public DateTime CreatedAt { get; set; }
}
