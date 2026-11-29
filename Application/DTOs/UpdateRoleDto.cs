using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class UpdateRoleDto
{
    [Required]
    public string Role { get; set; } = "";
}
