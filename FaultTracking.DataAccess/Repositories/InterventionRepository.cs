using FaultTracking.Common.Entities;
using FaultTracking.Common.Enums;
using FaultTracking.Data;
using FaultTracking.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FaultTracking.DataAccess.Repositories;

public class InterventionRepository : GenericRepository<Intervention>, IInterventionRepository
{
    public InterventionRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Intervention?> GetByIdWithDetailsAsync(int id) =>
        await _dbSet
            .Include(i => i.Fault)
            .Include(i => i.Team)
            .FirstOrDefaultAsync(i => i.Id == id);

    public async Task<List<Intervention>> GetByFaultIdAsync(int faultId) =>
        await _dbSet
            .Include(i => i.Fault)
            .Include(i => i.Team)
            .Where(i => i.FaultId == faultId)
            .OrderBy(i => i.AssignedAt)
            .ToListAsync();

    public async Task<List<Intervention>> GetActiveByTeamIdAsync(int teamId) =>
        await _dbSet
            .Include(i => i.Fault)
            .Include(i => i.Team)
            .Where(i => i.TeamId == teamId
                        && i.Status != InterventionStatus.Completed
                        && i.Status != InterventionStatus.Cancelled)
            .ToListAsync();
}
