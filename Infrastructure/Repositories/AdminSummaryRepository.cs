using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.DTOs;
using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AdminSummaryRepository : IAdminSummaryRepository
{
    private readonly AppDbContext _context;

    public AdminSummaryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AdminSummaryDto> GetSummaryAsync(int lowStockThreshold)
    {
        // Group orders by status in one SQL query
        var statusCounts = await _context.Orders
            .AsNoTracking()
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        int pending = statusCounts.FirstOrDefault(x => x.Status == OrderStatus.Pending)?.Count ?? 0;
        int shipped = statusCounts.FirstOrDefault(x => x.Status == OrderStatus.Shipped)?.Count ?? 0;
        int delivered = statusCounts.FirstOrDefault(x => x.Status == OrderStatus.Delivered)?.Count ?? 0;
        int cancelled = statusCounts.FirstOrDefault(x => x.Status == OrderStatus.Cancelled)?.Count ?? 0;

        // Low stock (1..threshold) and out of stock (0) kept separate so items aren't double-counted
        int lowStockCount = await _context.Products
            .AsNoTracking()
            .CountAsync(p => p.IsActive && p.Stock > 0 && p.Stock <= lowStockThreshold);

        int outOfStockCount = await _context.Products
            .AsNoTracking()
            .CountAsync(p => p.IsActive && p.Stock <= 0);

        // Delivered orders only; nullable decimal handles 0 delivered orders safely
        decimal totalSales = await _context.Orders
            .AsNoTracking()
            .Where(o => o.Status == OrderStatus.Delivered)
            .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;

        int customerCount = await _context.Users
            .AsNoTracking()
            .CountAsync(u => u.Role == Roles.User);

        List<Order> recentEntities = await _context.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Items)
            .OrderByDescending(o => o.OrderDate)
            .ThenByDescending(o => o.Id)
            .Take(5)
            .ToListAsync();

        List<AdminOrderSummaryDto> recentOrders = recentEntities
            .Select(AdminOrderSummaryDto.From)
            .ToList();

        return new AdminSummaryDto(
            pending,
            lowStockCount,
            outOfStockCount,
            totalSales,
            customerCount,
            new OrderStatusCountsDto(pending, shipped, delivered, cancelled),
            recentOrders);
    }
}
