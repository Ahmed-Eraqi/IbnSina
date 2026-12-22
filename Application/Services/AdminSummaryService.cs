using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.DTOs;
using Application.Interfaces;
using Application.Settings;

namespace Application.Services;

public class AdminSummaryService
{
    private readonly IAdminSummaryRepository _adminSummaryRepository;
    private readonly InventorySettings _inventory;

    public AdminSummaryService(
        IAdminSummaryRepository adminSummaryRepository,
        InventorySettings inventory)
    {
        _adminSummaryRepository = adminSummaryRepository;
        _inventory = inventory;
    }

    public async Task<AdminSummaryDto> GetSummaryAsync()
    {
        return await _adminSummaryRepository.GetSummaryAsync(_inventory.LowStockThreshold);
    }
}
