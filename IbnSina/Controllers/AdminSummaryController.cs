using Application.DTOs;
using Application.Services;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IbnSina.Controllers;

[ApiController]
[Route("api/admin/summary")]
[Authorize(Roles = Roles.Admin)]
public class AdminSummaryController : ControllerBase
{
    private readonly AdminSummaryService _adminSummaryService;

    public AdminSummaryController(AdminSummaryService adminSummaryService)
    {
        _adminSummaryService = adminSummaryService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(AdminSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<AdminSummaryDto>> GetSummary()
    {
        var summary = await _adminSummaryService.GetSummaryAsync();
        return Ok(summary);
    }
}
