using Application.DTOs;
using Application.Interfaces;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IbnSina.Controllers;

[ApiController]
[Route("api/admin/uploads")]
[Authorize(Roles = Roles.Admin)]
public class AdminUploadsController : ControllerBase
{
    private readonly IFileStorageService _fileStorageService;

    public AdminUploadsController(IFileStorageService fileStorageService)
    {
        _fileStorageService = fileStorageService;
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    [ProducesResponseType(typeof(UploadResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<UploadResponseDto>> Upload(
        IFormFile? file,
        [FromQuery] string folder = "products")
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { message = "Please choose an image file." });

        try
        {
            await using Stream stream = file.OpenReadStream();
            string url = await _fileStorageService.SaveImageAsync(stream, file.FileName, file.Length, folder);
            return Created(url, new UploadResponseDto(url));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
