using FaultTracking.Common.Dtos;

namespace FaultTracking.Business.Interfaces;

public interface ITeamService
{
    Task<List<TeamDto>> GetAllAsync();
    Task<TeamDto> CreateAsync(CreateTeamRequest request);
    Task<TeamDto> UpdateMyLocationAsync(int userId, UpdateLocationRequest request);
}
