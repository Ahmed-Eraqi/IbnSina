using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace IbnSina.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BannersController : ControllerBase
{
    private readonly BannerService _bannerService;

    public BannersController(BannerService bannerService)
    {
        _bannerService = bannerService;
    }

    [HttpGet]
    public async Task<ActionResult<List<BannerDto>>> GetActive()
    {
        var banners = await _bannerService.GetActiveAsync();
        return Ok(banners);
    }
}
