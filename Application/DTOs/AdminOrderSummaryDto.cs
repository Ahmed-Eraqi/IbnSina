using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.DTOs;

public record AdminOrderSummaryDto(
    int Id,
    string OrderNumber,
    DateTime OrderDate,
    string Status,
    decimal TotalAmount,
    int ItemCount,
    string PaymentMethod,
    string PaymentStatus,
    string CustomerName,
    string CustomerEmail,
    string? CustomerPhone)
{
    public static AdminOrderSummaryDto From(Order order)
    {
        return new AdminOrderSummaryDto(
            order.Id,
            order.OrderNumber,
            order.OrderDate,
            order.Status,
            order.TotalAmount,
            order.Items.Count,
            order.PaymentMethod,
            order.PaymentStatus,
            order.User?.FullName ?? "",
            order.User?.Email ?? "",
            order.User?.Phone);
    }
}
