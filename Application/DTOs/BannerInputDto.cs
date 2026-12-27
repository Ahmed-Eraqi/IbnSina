using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using Domain.Constants;

namespace Application.DTOs;

public class BannerInputDto
{
    [Required]
    [StringLength(100)]
    public string Title { get; set; } = "";

    [StringLength(200)]
    public string? Subtitle { get; set; }

    [Required]
    [StringLength(500)]
    public string ImageUrl { get; set; } = "";

    [StringLength(20)]
    public string ActionType { get; set; } = BannerActionTypes.None;

    public int? TargetId { get; set; }

    [Range(0, 1000)]
    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;
}
