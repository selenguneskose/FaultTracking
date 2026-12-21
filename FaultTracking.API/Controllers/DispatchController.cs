using FaultTracking.Business.Interfaces;
using FaultTracking.Common.Constants;
using FaultTracking.Common.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FaultTracking.API.Controllers;

[ApiController]
[Authorize(Roles = RoleNames.Staff)]
[Route("api/[controller]")]
public class DispatchController : ControllerBase
{
    private readonly IDispatchService _dispatchService;

    public DispatchController(IDispatchService dispatchService)
    {
        _dispatchService = dispatchService;
    }

    // Veritabanindaki view'dan: aktif arizalar + atanmis ekip
    [HttpGet("open-faults")]
    public async Task<ActionResult<List<OpenFaultDto>>> GetOpenFaults()
        => Ok(await _dispatchService.GetOpenFaultsAsync());

    // Veritabanindaki function'dan: arizaya en yakin musait ekipler
    [HttpGet("faults/{faultId:int}/nearest-teams")]
    public async Task<ActionResult<List<NearestTeamDto>>> GetNearestTeams(int faultId, [FromQuery] int limit = 3)
        => Ok(await _dispatchService.GetNearestTeamsAsync(faultId, limit));
}
