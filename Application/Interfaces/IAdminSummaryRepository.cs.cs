using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.DTOs;

namespace Application.Interfaces;

public interface IAdminSummaryRepository
{
    Task<AdminSummaryDto> GetSummaryAsync(int lowStockThreshold);
}
