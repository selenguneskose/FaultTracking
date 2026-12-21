using FaultTracking.Business.Exceptions;
using FaultTracking.Business.Interfaces;
using FaultTracking.Common.Dtos;
using FaultTracking.Common.Entities;
using FaultTracking.Common.Enums;
using FaultTracking.DataAccess.Interfaces;

namespace FaultTracking.Business.Services;

public class InterventionService : IInterventionService
{
    // Hangi durumdan hangisine gecilebilir (durum makinesi)
    private static readonly Dictionary<InterventionStatus, InterventionStatus[]> AllowedTransitions = new()
    {
        [InterventionStatus.Assigned] = [InterventionStatus.EnRoute, InterventionStatus.Cancelled],
        [InterventionStatus.EnRoute] = [InterventionStatus.OnSite, InterventionStatus.Cancelled],
        [InterventionStatus.OnSite] = [InterventionStatus.Completed, InterventionStatus.Cancelled]
    };

    private readonly IInterventionRepository _interventionRepository;
    private readonly IFaultRepository _faultRepository;
    private readonly ITeamRepository _teamRepository;

    public InterventionService(
        IInterventionRepository interventionRepository,
        IFaultRepository faultRepository,
        ITeamRepository teamRepository)
    {
        _interventionRepository = interventionRepository;
        _faultRepository = faultRepository;
        _teamRepository = teamRepository;
    }

    public async Task<InterventionDto> AssignAsync(AssignTeamRequest request)
    {
        var fault = await _faultRepository.GetByIdAsync(request.FaultId)
            ?? throw new NotFoundException("Ariza bulunamadi.");

        if (fault.Status != FaultStatus.Open)
        {
            throw new BusinessException("Sadece 'Open' durumundaki arizaya ekip atanabilir.");
        }

        var team = await _teamRepository.GetByIdAsync(request.TeamId)
            ?? throw new NotFoundException("Ekip bulunamadi.");

        if (team.Status != TeamStatus.Available)
        {
            throw new BusinessException("Ekip su an musait degil.");
        }

        fault.Status = FaultStatus.Assigned;
        team.Status = TeamStatus.Busy;

        var intervention = new Intervention
        {
            FaultId = fault.Id,
            TeamId = team.Id,
            Status = InterventionStatus.Assigned,
            AssignedAt = DateTime.UtcNow
        };

        // Tum depolar ayni DbContext'i paylasir; tek SaveChanges ile ariza, ekip ve
        // mudahale birlikte kaydedilir (ya hepsi ya hicbiri)
        await _interventionRepository.AddAsync(intervention);

        return await GetDtoAsync(intervention.Id);
    }

    public async Task<InterventionDto> UpdateStatusAsync(
        int id, UpdateInterventionStatusRequest request, int userId, UserRole role)
    {
        var intervention = await _interventionRepository.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException("Mudahale bulunamadi.");

        // Ekip sefi sadece kendi ekibinin mudahalesini guncelleyebilir
        if (role == UserRole.TeamLeader && intervention.Team.LeaderUserId != userId)
        {
            throw new ForbiddenException("Bu mudahale sizin ekibinize ait degil.");
        }

        if (!AllowedTransitions.TryGetValue(intervention.Status, out var allowed)
            || !allowed.Contains(request.Status))
        {
            throw new BusinessException(
                $"{intervention.Status} durumundan {request.Status} durumuna gecilemez.");
        }

        var fault = intervention.Fault;
        var team = intervention.Team;
        var now = DateTime.UtcNow;

        switch (request.Status)
        {
            case InterventionStatus.EnRoute:
                team.Status = TeamStatus.EnRoute;
                break;

            case InterventionStatus.OnSite:
                team.Status = TeamStatus.Busy;
                team.Latitude = fault.Latitude;
                team.Longitude = fault.Longitude;
                fault.Status = FaultStatus.InProgress;
                intervention.StartedAt = now;
                break;

            case InterventionStatus.Completed:
                team.Status = TeamStatus.Available;
                team.Latitude = fault.Latitude;
                team.Longitude = fault.Longitude;
                fault.Status = FaultStatus.Resolved;
                fault.ResolvedAt = now;
                intervention.CompletedAt = now;
                break;

            case InterventionStatus.Cancelled:
                team.Status = TeamStatus.Available;
                fault.Status = FaultStatus.Open;
                intervention.CompletedAt = now;
                break;
        }

        intervention.Status = request.Status;

        if (!string.IsNullOrWhiteSpace(request.Notes))
        {
            intervention.Notes = request.Notes.Trim();
        }

        await _interventionRepository.UpdateAsync(intervention);
        return ToDto(intervention);
    }

    public async Task<List<InterventionDto>> GetByFaultAsync(int faultId)
    {
        var interventions = await _interventionRepository.GetByFaultIdAsync(faultId);
        return interventions.Select(ToDto).ToList();
    }

    public async Task<List<InterventionDto>> GetMyActiveAsync(int userId)
    {
        var team = await _teamRepository.GetByLeaderUserIdAsync(userId)
            ?? throw new NotFoundException("Bu kullaniciya bagli bir ekip yok.");

        var interventions = await _interventionRepository.GetActiveByTeamIdAsync(team.Id);
        return interventions.Select(ToDto).ToList();
    }

    private async Task<InterventionDto> GetDtoAsync(int id)
    {
        var intervention = await _interventionRepository.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException("Mudahale bulunamadi.");

        return ToDto(intervention);
    }

    private static InterventionDto ToDto(Intervention intervention) => new()
    {
        Id = intervention.Id,
        FaultId = intervention.FaultId,
        FaultDescription = intervention.Fault.Description,
        FaultLatitude = intervention.Fault.Latitude,
        FaultLongitude = intervention.Fault.Longitude,
        TeamId = intervention.TeamId,
        TeamName = intervention.Team.Name,
        Status = intervention.Status.ToString(),
        AssignedAt = intervention.AssignedAt,
        StartedAt = intervention.StartedAt,
        CompletedAt = intervention.CompletedAt,
        Notes = intervention.Notes
    };
}
