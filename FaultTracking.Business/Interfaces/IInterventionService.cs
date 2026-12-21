using FaultTracking.Common.Dtos;
using FaultTracking.Common.Enums;

namespace FaultTracking.Business.Interfaces;

public interface IInterventionService
{
    Task<InterventionDto> AssignAsync(AssignTeamRequest request);
    Task<InterventionDto> UpdateStatusAsync(int id, UpdateInterventionStatusRequest request, int userId, UserRole role);
    Task<List<InterventionDto>> GetByFaultAsync(int faultId);
    Task<List<InterventionDto>> GetMyActiveAsync(int userId);
}
