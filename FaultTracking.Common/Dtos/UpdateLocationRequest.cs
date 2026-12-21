using System.ComponentModel.DataAnnotations;

namespace FaultTracking.Common.Dtos;

public class UpdateLocationRequest
{
    [Range(-90, 90)]
    public double Latitude { get; set; }

    [Range(-180, 180)]
    public double Longitude { get; set; }
}
