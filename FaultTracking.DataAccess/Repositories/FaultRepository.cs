using FaultTracking.Common.Entities;
using FaultTracking.Common.Enums;
using FaultTracking.Data;
using FaultTracking.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FaultTracking.DataAccess.Repositories;

public class FaultRepository : GenericRepository<Fault>, IFaultRepository
{
    public FaultRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<Fault>> GetMapFaultsAsync()
    {
        var visibleStatuses = new[] { FaultStatus.Open, FaultStatus.Assigned, FaultStatus.InProgress };

        return await _dbSet
            .Include(f => f.Equipment)
            .Where(f => visibleStatuses.Contains(f.Status))
            .ToListAsync();
    }

    public async Task<List<Fault>> GetPendingReportsAsync() =>
        await _dbSet
            .Include(f => f.ReportedBy)
            .Where(f => f.Status == FaultStatus.Reported)
            .OrderBy(f => f.CreatedAt)
            .ToListAsync();

    public async Task<Fault?> GetByIdWithDetailsAsync(int id) =>
        await _dbSet
            .Include(f => f.Equipment)
            .Include(f => f.ReportedBy)
            .Include(f => f.Interventions).ThenInclude(i => i.Team)
            .FirstOrDefaultAsync(f => f.Id == id);

    // Veritabanindaki vw_open_faults gorunumunu okur
    public async Task<List<OpenFaultView>> GetOpenFaultSummariesAsync() =>
        await _context.OpenFaults
            .OrderByDescending(v => v.Priority)
            .ThenBy(v => v.CreatedAt)
            .ToListAsync();

    // Veritabanindaki fn_nearest_available_teams fonksiyonunu cagirir
    public async Task<List<NearestTeamResult>> GetNearestAvailableTeamsAsync(int faultId, int limit) =>
        await _context.NearestTeams
            .FromSqlInterpolated($"SELECT * FROM fn_nearest_available_teams({faultId}, {limit})")
            .ToListAsync();
}
