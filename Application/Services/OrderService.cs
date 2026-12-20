using Application.DTOs;
using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;

namespace Application.Services;

public class OrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICartRepository _cartRepository;
    private readonly IUserRepository _userRepository;

    public OrderService(
        IOrderRepository orderRepository,
        ICartRepository cartRepository,
        IUserRepository userRepository)
    {
        _orderRepository = orderRepository;
        _cartRepository = cartRepository;
        _userRepository = userRepository;
    }

    public async Task<OrderDto> CheckoutAsync(int userId, CheckoutDto input)
    {
        // 1) Load the cart with product details
        List<CartItem> cartLines = await _cartRepository.GetByUserAsync(userId);

        // 2) Empty cart -> 400
        if (cartLines.Count == 0)
            throw new ArgumentException("Your cart is empty.");

        // 3) Resolve shipping address (fall back to the saved profile address if left blank)
        User? user = null;
        if (string.IsNullOrWhiteSpace(input.ShippingAddress) || input.SaveAddress)
        {
            user = await _userRepository.GetByIdAsync(userId);
        }

        string shippingAddress = string.IsNullOrWhiteSpace(input.ShippingAddress)
            ? (user?.Address ?? "").Trim()
            : input.ShippingAddress.Trim();

        if (string.IsNullOrWhiteSpace(shippingAddress))
            throw new ArgumentException("Please enter a shipping address or save one in your profile.");

        if (shippingAddress.Length < 5 || shippingAddress.Length > 300)
            throw new ArgumentException("Shipping address must be between 5 and 300 characters.");

        // 4) Check every line BEFORE changing anything
        foreach (CartItem line in cartLines)
        {
            Product product = line.Product!;

            if (!product.IsActive)
                throw new ArgumentException($"{product.Name} is no longer available. Remove it from your cart.");

            if (line.Quantity > product.Stock)
                throw new ArgumentException($"Only {product.Stock} in stock for {product.Name}.");
        }

        // 5) Build the order and its items (name and price are copied = snapshot)
        Order order = new Order
        {
            OrderNumber = CreateOrderNumber(),
            UserId = userId,
            ShippingAddress = shippingAddress,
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

            // 6) Decrease stock (saved together with the order, in one transaction)
            product.Stock -= line.Quantity;
        }

        order.TotalAmount = order.Items.Sum(i => i.Subtotal);

        // Optionally save this address to the user's profile in the same transaction
        if (input.SaveAddress && user != null)
        {
            user.Address = shippingAddress;
        }

        // 7) Transaction: save order + items + new stock + optional saved address, clear cart, commit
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

    public async Task<OrderDto?> CancelAsync(int userId, int orderId)
    {
        Order? order = await _orderRepository.GetByIdForUserWithProductsAsync(orderId, userId);
        if (order == null)
            return null;

        if (order.Status == OrderStatus.Cancelled)
            throw new InvalidOperationException("This order is already cancelled.");

        if (order.Status != OrderStatus.Pending)
            throw new InvalidOperationException("Only pending orders can be cancelled.");

        order.Status = OrderStatus.Cancelled;

        foreach (OrderItem item in order.Items)
        {
            if (item.Product != null)
                item.Product.Stock += item.Quantity;
        }

        await _orderRepository.CancelOrderAsync(order);
        return OrderDto.From(order);
    }

    public async Task<PagedResult<AdminOrderSummaryDto>> GetAllForAdminAsync(string? status, int page, int pageSize)
    {
        string? cleanStatus = null;

        if (!string.IsNullOrWhiteSpace(status))
        {
            cleanStatus = status.Trim();
            if (!OrderStatus.IsValid(cleanStatus))
                throw new ArgumentException("Status must be Pending, Shipped, Delivered, or Cancelled.");
        }

        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);

        PagedResult<Order> result = await _orderRepository.GetAllPageAsync(cleanStatus, page, pageSize);
        List<AdminOrderSummaryDto> items = result.Items.Select(AdminOrderSummaryDto.From).ToList();

        return new PagedResult<AdminOrderSummaryDto>(items, result.Total, result.Page, result.PageSize);
    }

    public async Task<AdminOrderDto?> GetByIdForAdminAsync(int orderId)
    {
        Order? order = await _orderRepository.GetByIdForAdminAsync(orderId);
        if (order == null)
            return null;

        return AdminOrderDto.From(order);
    }

    public async Task<AdminOrderDto?> UpdateStatusAsync(int orderId, string status)
    {
        string nextStatus = status.Trim();

        if (!OrderStatus.IsValid(nextStatus))
            throw new ArgumentException("Status must be Pending, Shipped, Delivered, or Cancelled.");

        Order? order = await _orderRepository.GetByIdForAdminAsync(orderId);
        if (order == null)
            return null;

        if (!OrderStatus.CanAdvance(order.Status, nextStatus))
            throw new InvalidOperationException($"Cannot change order status from {order.Status} to {nextStatus}.");

        order.Status = nextStatus;
        // Later (Batch 2): when a CashOnDelivery order becomes Delivered, also mark PaymentStatus = Paid.

        await _orderRepository.SaveChangesAsync();
        return AdminOrderDto.From(order);
    }

    private static string CreateOrderNumber()
    {
        string datePart = DateTime.UtcNow.ToString("yyyyMMdd");
        string randomPart = Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant();
        return $"ORD-{datePart}-{randomPart}";
    }
}