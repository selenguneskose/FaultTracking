using FaultTracking.Business.Exceptions;
using FaultTracking.Business.Interfaces;
using FaultTracking.Common.Dtos;
using FaultTracking.DataAccess.Interfaces;

namespace FaultTracking.Business.Services;

public class DispatchService : IDispatchService
{
    private readonly IFaultRepository _faultRepository;

    public DispatchService(IFaultRepository faultRepository)
    {
        _faultRepository = faultRepository;
    }

    public async Task<List<OpenFaultDto>> GetOpenFaultsAsync()
    {
        var rows = await _faultRepository.GetOpenFaultSummariesAsync();

        return rows.Select(r => new OpenFaultDto
        {
            FaultId = r.FaultId,
            Description = r.Description,
            Priority = r.Priority.ToString(),
            Status = r.Status.ToString(),
            Latitude = r.Latitude,
            Longitude = r.Longitude,
            CreatedAt = r.CreatedAt,
            EquipmentCode = r.EquipmentCode,
            TeamId = r.TeamId,
            TeamName = r.TeamName,
            InterventionStatus = r.CurrentInterventionStatus?.ToString()
        }).ToList();
    }

    public async Task<List<NearestTeamDto>> GetNearestTeamsAsync(int faultId, int limit)
    {
        _ = await _faultRepository.GetByIdAsync(faultId)
            ?? throw new NotFoundException("Ariza bulunamadi.");

        var count = Math.Clamp(limit, 1, 10);
        var rows = await _faultRepository.GetNearestAvailableTeamsAsync(faultId, count);

        return rows.Select(r => new NearestTeamDto
        {
            TeamId = r.TeamId,
            TeamName = r.TeamName,
            DistanceKm = Math.Round(r.DistanceKm, 2)
        }).ToList();
    }
}
