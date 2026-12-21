using System.Security.Claims;
using FaultTracking.Business.Interfaces;
using FaultTracking.Common.Constants;
using FaultTracking.Common.Dtos;
using FaultTracking.Common.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FaultTracking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FaultsController : ControllerBase
{
    private readonly IFaultService _faultService;

    public FaultsController(IFaultService faultService)
    {
        _faultService = faultService;
    }

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private UserRole CurrentUserRole => Enum.Parse<UserRole>(User.FindFirstValue(ClaimTypes.Role)!);

    // Harita herkese acik (login gerekmez)
    [HttpGet("map")]
    public async Task<ActionResult<List<FaultMapDto>>> GetMap()
        => Ok(await _faultService.GetMapFaultsAsync());

    [Authorize(Roles = RoleNames.Staff)]
    [HttpGet("pending")]
    public async Task<ActionResult<List<FaultDetailDto>>> GetPending()
        => Ok(await _faultService.GetPendingReportsAsync());

    [Authorize(Roles = RoleNames.Staff)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<FaultDetailDto>> GetById(int id)
        => Ok(await _faultService.GetByIdAsync(id));

    // Giris yapmis herkes ariza bildirebilir
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<FaultDetailDto>> Create(CreateFaultRequest request)
        => Ok(await _faultService.CreateAsync(request, CurrentUserId, CurrentUserRole));

    [Authorize(Roles = RoleNames.Staff)]
    [HttpPost("{id:int}/approve")]
    public async Task<ActionResult<FaultDetailDto>> Approve(int id)
        => Ok(await _faultService.ApproveAsync(id));

    [Authorize(Roles = RoleNames.Staff)]
    [HttpPost("{id:int}/reject")]
    public async Task<ActionResult<FaultDetailDto>> Reject(int id)
        => Ok(await _faultService.RejectAsync(id));
}
