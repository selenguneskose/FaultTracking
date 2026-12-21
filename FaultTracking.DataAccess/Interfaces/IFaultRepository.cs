using FaultTracking.Common.Entities;

namespace FaultTracking.DataAccess.Interfaces;

public interface IFaultRepository : IRepository<Fault>
{
    Task<List<Fault>> GetMapFaultsAsync();
    Task<List<Fault>> GetPendingReportsAsync();
    Task<Fault?> GetByIdWithDetailsAsync(int id);
    Task<List<OpenFaultView>> GetOpenFaultSummariesAsync();
    Task<List<NearestTeamResult>> GetNearestAvailableTeamsAsync(int faultId, int limit);
}
