using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.DTOs;

public record OrderSummaryDto(
    int Id,
    string OrderNumber,
    DateTime OrderDate,
    string Status,
    decimal TotalAmount,
    int ItemCount,
    string PaymentMethod,
    string PaymentStatus)
{
    public static OrderSummaryDto From(Order order)
    {
        return new OrderSummaryDto(
            order.Id,
            order.OrderNumber,
            order.OrderDate,
            order.Status,
            order.TotalAmount,
            order.Items.Count,
            order.PaymentMethod,
            order.PaymentStatus);
    }
}
