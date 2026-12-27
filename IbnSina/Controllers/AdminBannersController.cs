using Application.DTOs;
using Application.Services;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IbnSina.Controllers;

[ApiController]
[Route("api/admin/banners")]
[Authorize(Roles = Roles.Admin)]
public class AdminBannersController : ControllerBase
{
    private readonly BannerService _bannerService;

    public AdminBannersController(BannerService bannerService)
    {
        _bannerService = bannerService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<BannerDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<BannerDto>>> GetAll()
    {
        var banners = await _bannerService.GetAllForAdminAsync();
        return Ok(banners);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(BannerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BannerDto>> GetById(int id)
    {
        var banner = await _bannerService.GetByIdAsync(id);
        if (banner == null)
            return NotFound(new { message = "Banner not found." });

        return Ok(banner);
    }

    [HttpPost]
    [ProducesResponseType(typeof(BannerDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<BannerDto>> Create(BannerInputDto input)
    {
        try
        {
            var created = await _bannerService.CreateAsync(input);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(BannerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BannerDto>> Update(int id, BannerInputDto input)
    {
        try
        {
            var updated = await _bannerService.UpdateAsync(id, input);
            if (updated == null)
                return NotFound(new { message = "Banner not found." });

            return Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}/visibility")]
    [ProducesResponseType(typeof(BannerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BannerDto>> UpdateVisibility(int id, UpdateVisibilityDto input)
    {
        var updated = await _bannerService.UpdateVisibilityAsync(id, input.IsActive);
        if (updated == null)
            return NotFound(new { message = "Banner not found." });

        return Ok(updated);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        bool deleted = await _bannerService.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { message = "Banner not found." });

        return NoContent();
    }
}
