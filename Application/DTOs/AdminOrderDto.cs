using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.DTOs;

public record AdminOrderDto(
    int Id,
    string OrderNumber,
    DateTime OrderDate,
    string Status,
    decimal TotalAmount,
    string ShippingAddress,
    string? ContactPhone,
    string PaymentMethod,
    string PaymentStatus,
    string? PaymentReference,
    string CustomerName,
    string CustomerEmail,
    string? CustomerPhone,
    List<OrderItemDto> Items)
{
    public static AdminOrderDto From(Order order)
    {
        List<OrderItemDto> items = order.Items
            .Select(i => new OrderItemDto(i.ProductId, i.ProductName, i.UnitPrice, i.Quantity, i.Subtotal))
            .ToList();

        return new AdminOrderDto(
            order.Id,
            order.OrderNumber,
            order.OrderDate,
            order.Status,
            order.TotalAmount,
            order.ShippingAddress,
            order.ContactPhone,
            order.PaymentMethod,
            order.PaymentStatus,
            order.PaymentReference,
            order.User?.FullName ?? "",
            order.User?.Email ?? "",
            order.User?.Phone,
            items);
    }
}
