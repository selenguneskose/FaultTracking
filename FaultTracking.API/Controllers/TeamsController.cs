using FaultTracking.API.Extensions;
using FaultTracking.Business.Interfaces;
using FaultTracking.Common.Constants;
using FaultTracking.Common.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FaultTracking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamsController : ControllerBase
{
    private readonly ITeamService _teamService;

    public TeamsController(ITeamService teamService)
    {
        _teamService = teamService;
    }

    [Authorize(Roles = RoleNames.Staff)]
    [HttpGet]
    public async Task<ActionResult<List<TeamDto>>> GetAll()
        => Ok(await _teamService.GetAllAsync());

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost]
    public async Task<ActionResult<TeamDto>> Create(CreateTeamRequest request)
        => Ok(await _teamService.CreateAsync(request));

    [Authorize(Roles = RoleNames.TeamLeader)]
    [HttpPut("my/location")]
    public async Task<ActionResult<TeamDto>> UpdateMyLocation(UpdateLocationRequest request)
        => Ok(await _teamService.UpdateMyLocationAsync(User.GetUserId(), request));
}
