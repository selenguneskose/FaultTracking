using FaultTracking.Common.Entities;
using FaultTracking.Common.Enums;
using FaultTracking.Data;
using FaultTracking.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FaultTracking.DataAccess.Repositories;

public class TeamRepository : GenericRepository<Team>, ITeamRepository
{
    public TeamRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<Team>> GetAllWithLeaderAsync() =>
        await _dbSet.Include(t => t.Leader).OrderBy(t => t.Name).ToListAsync();

    public async Task<List<Team>> GetAvailableTeamsAsync() =>
        await _dbSet.Where(t => t.Status == TeamStatus.Available).ToListAsync();

    public async Task<Team?> GetByLeaderUserIdAsync(int userId) =>
        await _dbSet.Include(t => t.Leader).FirstOrDefaultAsync(t => t.LeaderUserId == userId);
}
