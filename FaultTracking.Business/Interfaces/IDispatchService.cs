using FaultTracking.Common.Dtos;

namespace FaultTracking.Business.Interfaces;

public interface IDispatchService
{
    Task<List<OpenFaultDto>> GetOpenFaultsAsync();
    Task<List<NearestTeamDto>> GetNearestTeamsAsync(int faultId, int limit);
}
