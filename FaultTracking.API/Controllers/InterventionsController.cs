using FaultTracking.API.Extensions;
using FaultTracking.Business.Interfaces;
using FaultTracking.Common.Constants;
using FaultTracking.Common.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FaultTracking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InterventionsController : ControllerBase
{
    private readonly IInterventionService _interventionService;

    public InterventionsController(IInterventionService interventionService)
    {
        _interventionService = interventionService;
    }

    [Authorize(Roles = RoleNames.Staff)]
    [HttpPost]
    public async Task<ActionResult<InterventionDto>> Assign(AssignTeamRequest request)
        => Ok(await _interventionService.AssignAsync(request));

    [Authorize(Roles = RoleNames.Staff)]
    [HttpGet("fault/{faultId:int}")]
    public async Task<ActionResult<List<InterventionDto>>> GetByFault(int faultId)
        => Ok(await _interventionService.GetByFaultAsync(faultId));

    [Authorize(Roles = RoleNames.TeamLeader)]
    [HttpGet("my")]
    public async Task<ActionResult<List<InterventionDto>>> GetMyActive()
        => Ok(await _interventionService.GetMyActiveAsync(User.GetUserId()));

    [Authorize(Roles = RoleNames.Staff + "," + RoleNames.TeamLeader)]
    [HttpPut("{id:int}/status")]
    public async Task<ActionResult<InterventionDto>> UpdateStatus(int id, UpdateInterventionStatusRequest request)
        => Ok(await _interventionService.UpdateStatusAsync(id, request, User.GetUserId(), User.GetRole()));
}
