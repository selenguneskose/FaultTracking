using FaultTracking.Business.Exceptions;
using FaultTracking.Business.Interfaces;
using FaultTracking.Common.Dtos;
using FaultTracking.Common.Entities;
using FaultTracking.Common.Enums;
using FaultTracking.DataAccess.Interfaces;

namespace FaultTracking.Business.Services;

public class TeamService : ITeamService
{
    private readonly ITeamRepository _teamRepository;
    private readonly IUserRepository _userRepository;

    public TeamService(ITeamRepository teamRepository, IUserRepository userRepository)
    {
        _teamRepository = teamRepository;
        _userRepository = userRepository;
    }

    public async Task<List<TeamDto>> GetAllAsync()
    {
        var teams = await _teamRepository.GetAllWithLeaderAsync();
        return teams.Select(ToDto).ToList();
    }

    public async Task<TeamDto> CreateAsync(CreateTeamRequest request)
    {
        var leader = await _userRepository.GetByIdAsync(request.LeaderUserId)
            ?? throw new NotFoundException("Ekip sefi olarak secilen kullanici bulunamadi.");

        if (leader.Role != UserRole.TeamLeader)
        {
            throw new BusinessException("Ekip sefi 'TeamLeader' rolune sahip olmali.");
        }

        if (await _teamRepository.GetByLeaderUserIdAsync(leader.Id) is not null)
        {
            throw new BusinessException("Bu kullanici zaten baska bir ekibin sefi.");
        }

        var team = new Team
        {
            Name = request.Name.Trim(),
            Status = TeamStatus.Available,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            LeaderUserId = leader.Id,
            Leader = leader
        };

        await _teamRepository.AddAsync(team);
        return ToDto(team);
    }

    public async Task<TeamDto> UpdateMyLocationAsync(int userId, UpdateLocationRequest request)
    {
        var team = await _teamRepository.GetByLeaderUserIdAsync(userId)
            ?? throw new NotFoundException("Bu kullaniciya bagli bir ekip yok.");

        team.Latitude = request.Latitude;
        team.Longitude = request.Longitude;

        await _teamRepository.UpdateAsync(team);
        return ToDto(team);
    }

    private static TeamDto ToDto(Team team) => new()
    {
        Id = team.Id,
        Name = team.Name,
        Status = team.Status.ToString(),
        Latitude = team.Latitude,
        Longitude = team.Longitude,
        LeaderUserId = team.LeaderUserId,
        LeaderName = team.Leader.FullName
    };
}
