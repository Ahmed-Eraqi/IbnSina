using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Application.DTOs;

public record CartItemDto(
    int Id,
    int ProductId,
    string ProductName,
    decimal UnitPrice,
    decimal? OriginalUnitPrice,
    int? DiscountPercent,
    int Quantity,
    decimal LineTotal,
    string? ImageUrl,
    int Stock,
    bool IsAvailable);
