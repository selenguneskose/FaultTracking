using FaultTracking.Common.Dtos;
using FaultTracking.Common.Enums;

namespace FaultTracking.Business.Interfaces;

public interface IFaultService
{
    Task<List<FaultMapDto>> GetMapFaultsAsync();
    Task<List<FaultDetailDto>> GetPendingReportsAsync();
    Task<FaultDetailDto> GetByIdAsync(int id);
    Task<FaultDetailDto> CreateAsync(CreateFaultRequest request, int userId, UserRole role);
    Task<FaultDetailDto> ApproveAsync(int id);
    Task<FaultDetailDto> RejectAsync(int id);
}
