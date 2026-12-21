using FaultTracking.Common.Entities;

namespace FaultTracking.DataAccess.Interfaces;

public interface ITeamRepository : IRepository<Team>
{
    Task<List<Team>> GetAllWithLeaderAsync();
    Task<List<Team>> GetAvailableTeamsAsync();
    Task<Team?> GetByLeaderUserIdAsync(int userId);
}
