using FaultTracking.Business.Exceptions;
using FaultTracking.Business.Interfaces;
using FaultTracking.Common.Dtos;
using FaultTracking.Common.Entities;
using FaultTracking.Common.Enums;
using FaultTracking.DataAccess.Interfaces;

namespace FaultTracking.Business.Services;

public class FaultService : IFaultService
{
    private readonly IFaultRepository _faultRepository;
    private readonly IEquipmentRepository _equipmentRepository;

    public FaultService(IFaultRepository faultRepository, IEquipmentRepository equipmentRepository)
    {
        _faultRepository = faultRepository;
        _equipmentRepository = equipmentRepository;
    }

    public async Task<List<FaultMapDto>> GetMapFaultsAsync()
    {
        var faults = await _faultRepository.GetMapFaultsAsync();
        return faults.Select(ToMapDto).ToList();
    }

    public async Task<List<FaultDetailDto>> GetPendingReportsAsync()
    {
        var faults = await _faultRepository.GetPendingReportsAsync();
        return faults.Select(ToDetailDto).ToList();
    }

    public async Task<FaultDetailDto> GetByIdAsync(int id)
    {
        var fault = await _faultRepository.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException("Ariza bulunamadi.");

        return ToDetailDto(fault);
    }

    public async Task<FaultDetailDto> CreateAsync(CreateFaultRequest request, int userId, UserRole role)
    {
        var isStaff = role is UserRole.Operator or UserRole.Admin;

        if (isStaff && request.EquipmentId is not null)
        {
            var equipment = await _equipmentRepository.GetByIdAsync(request.EquipmentId.Value);
            if (equipment is null)
            {
                throw new NotFoundException("Ekipman bulunamadi.");
            }
        }

        var fault = new Fault
        {
            Description = request.Description.Trim(),
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            ReportedByUserId = userId,
            EquipmentId = isStaff ? request.EquipmentId : null,
            Priority = isStaff ? request.Priority ?? FaultPriority.Medium : FaultPriority.Medium,
            Status = isStaff ? FaultStatus.Open : FaultStatus.Reported,
            CreatedAt = DateTime.UtcNow
        };

        await _faultRepository.AddAsync(fault);
        return await GetByIdAsync(fault.Id);
    }

    public Task<FaultDetailDto> ApproveAsync(int id) => ChangeReportStatusAsync(id, FaultStatus.Open);

    public Task<FaultDetailDto> RejectAsync(int id) => ChangeReportStatusAsync(id, FaultStatus.Rejected);

    private async Task<FaultDetailDto> ChangeReportStatusAsync(int id, FaultStatus newStatus)
    {
        var fault = await _faultRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Ariza bulunamadi.");

        if (fault.Status != FaultStatus.Reported)
        {
            throw new BusinessException("Sadece onay bekleyen bildirimler onaylanabilir veya reddedilebilir.");
        }

        fault.Status = newStatus;
        await _faultRepository.UpdateAsync(fault);

        return await GetByIdAsync(id);
    }

    private static FaultMapDto ToMapDto(Fault fault) => new()
    {
        Id = fault.Id,
        Description = fault.Description,
        Priority = fault.Priority.ToString(),
        Status = fault.Status.ToString(),
        Latitude = fault.Latitude,
        Longitude = fault.Longitude,
        EquipmentCode = fault.Equipment?.Code,
        CreatedAt = fault.CreatedAt
    };

    private static FaultDetailDto ToDetailDto(Fault fault) => new()
    {
        Id = fault.Id,
        Description = fault.Description,
        Priority = fault.Priority.ToString(),
        Status = fault.Status.ToString(),
        Latitude = fault.Latitude,
        Longitude = fault.Longitude,
        EquipmentCode = fault.Equipment?.Code,
        CreatedAt = fault.CreatedAt,
        EquipmentId = fault.EquipmentId,
        ReportedByUserId = fault.ReportedByUserId,
        ReportedByName = fault.ReportedBy.FullName,
        ResolvedAt = fault.ResolvedAt
    };
}
