using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class RefreshRequestDto
{
    [Required]
    public string RefreshToken { get; set; } = "";
}
