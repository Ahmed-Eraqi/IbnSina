using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs;

public record OrderStatusCountsDto(
    int Pending,
    int Shipped,
    int Delivered,
    int Cancelled);

public record AdminSummaryDto(
    int PendingOrders,
    int LowStockCount,
    int OutOfStockCount,
    decimal TotalSales,
    int CustomerCount,
    OrderStatusCountsDto OrdersByStatus,
    List<AdminOrderSummaryDto> RecentOrders);
