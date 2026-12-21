using FaultTracking.Common.Entities;

namespace FaultTracking.DataAccess.Interfaces;

public interface IInterventionRepository : IRepository<Intervention>
{
    Task<Intervention?> GetByIdWithDetailsAsync(int id);
    Task<List<Intervention>> GetByFaultIdAsync(int faultId);
    Task<List<Intervention>> GetActiveByTeamIdAsync(int teamId);
}
