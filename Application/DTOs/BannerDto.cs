using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;

namespace Application.DTOs;

public record BannerDto(
    int Id,
    string Title,
    string? Subtitle,
    string ImageUrl,
    string ActionType,
    int? TargetId,
    int SortOrder,
    bool IsActive)
{
    public static BannerDto From(Banner banner)
    {
        return new BannerDto(
            banner.Id,
            banner.Title,
            banner.Subtitle,
            banner.ImageUrl,
            banner.ActionType,
            banner.TargetId,
            banner.SortOrder,
            banner.IsActive);
    }
}
