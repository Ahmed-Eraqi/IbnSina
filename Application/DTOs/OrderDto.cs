using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.DTOs;

public record OrderDto(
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
    List<OrderItemDto> Items)
{
    public static OrderDto From(Order order)
    {
        List<OrderItemDto> items = order.Items
            .Select(i => new OrderItemDto(i.ProductId, i.ProductName, i.UnitPrice, i.Quantity, i.Subtotal))
            .ToList();

        return new OrderDto(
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
            items);
    }
}
