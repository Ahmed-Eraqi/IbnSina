using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.DTOs;
using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;

namespace Application.Services;

public class OrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICartRepository _cartRepository;

    public OrderService(IOrderRepository orderRepository, ICartRepository cartRepository)
    {
        _orderRepository = orderRepository;
        _cartRepository = cartRepository;
    }

    public async Task<OrderDto> CheckoutAsync(int userId, CheckoutDto input)
    {
        // 2) Load the cart with product details
        List<CartItem> cartLines = await _cartRepository.GetByUserAsync(userId);

        // 3) Empty cart -> 400
        if (cartLines.Count == 0)
            throw new ArgumentException("Your cart is empty.");

        // 4) Check every line before changing anything
        foreach (CartItem line in cartLines)
        {
            Product product = line.Product!;

            if (!product.IsActive)
                throw new ArgumentException($"{product.Name} is no longer available. Remove it from your cart.");

            if (line.Quantity > product.Stock)
                throw new ArgumentException($"Only {product.Stock} in stock for {product.Name}.");
        }

        // 6) Build the order and its items (name and price are copied = snapshot)
        Order order = new Order
        {
            OrderNumber = CreateOrderNumber(),
            UserId = userId,
            ShippingAddress = input.ShippingAddress.Trim(),
            Status = OrderStatus.Pending
        };

        foreach (CartItem line in cartLines)
        {
            Product product = line.Product!;

            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = line.Quantity,
                Subtotal = product.Price * line.Quantity
            });

            // 7) Decrease stock (saved together with the order, in one transaction)
            product.Stock -= line.Quantity;
        }

        order.TotalAmount = order.Items.Sum(i => i.Subtotal);

        // 5, 7, 8) Transaction: save order + items + new stock, clear the cart, commit
        await _orderRepository.PlaceOrderAsync(order, cartLines);

        return OrderDto.From(order);
    }

    public async Task<List<OrderSummaryDto>> GetMyOrdersAsync(int userId)
    {
        List<Order> orders = await _orderRepository.GetByUserAsync(userId);
        return orders.Select(OrderSummaryDto.From).ToList();
    }

    public async Task<OrderDto?> GetByIdAsync(int userId, int orderId)
    {
        Order? order = await _orderRepository.GetByIdForUserAsync(orderId, userId);
        if (order == null)
            return null;

        return OrderDto.From(order);
    }

    private static string CreateOrderNumber()
    {
        string datePart = DateTime.UtcNow.ToString("yyyyMMdd");
        string randomPart = Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant();
        return $"ORD-{datePart}-{randomPart}";
    }
}
