using FaultTracking.Common.Entities;

namespace FaultTracking.DataAccess.Interfaces;

public interface IInterventionRepository : IRepository<Intervention>
{
    Task<List<Intervention>> GetByFaultIdAsync(int faultId);
    Task<List<Intervention>> GetActiveByTeamIdAsync(int teamId);
}
