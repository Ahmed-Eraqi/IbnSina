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
    private readonly ValidationService _validationService;
    private readonly IPaymentService _paymentService;

    public OrderService(
        IOrderRepository orderRepository,
        ICartRepository cartRepository,
        IUserRepository userRepository,
        ValidationService validationService,
        IPaymentService paymentService)
    {
        _orderRepository = orderRepository;
        _cartRepository = cartRepository;
        _userRepository = userRepository;
        _validationService = validationService;
        _paymentService = paymentService;
    }

    public async Task<OrderDto> CheckoutAsync(int userId, CheckoutDto input)
    {
        // 1) Load the cart with product details
        List<CartItem> cartLines = await _cartRepository.GetByUserAsync(userId);

        // 2) Empty cart -> 400
        if (cartLines.Count == 0)
            throw new ArgumentException("Your cart is empty.");

        // 3) Validate payment method
        string paymentMethod = string.IsNullOrWhiteSpace(input.PaymentMethod)
            ? PaymentMethods.CashOnDelivery
            : input.PaymentMethod.Trim();

        if (!PaymentMethods.IsValid(paymentMethod))
            throw new ArgumentException("Payment method must be CashOnDelivery or Card.");

        // 4) Load user only when we need a fallback value or need to save the address
        User? user = null;
        if (string.IsNullOrWhiteSpace(input.ShippingAddress)
            || string.IsNullOrWhiteSpace(input.ContactPhone)
            || input.SaveAddress)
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

        // Clean typed phone if provided; otherwise fall back to the saved profile phone
        string? contactPhone = string.IsNullOrWhiteSpace(input.ContactPhone)
            ? user?.Phone
            : _validationService.CleanPhone(input.ContactPhone);

        // 5) Check every line BEFORE changing anything
        foreach (CartItem line in cartLines)
        {
            Product product = line.Product!;

            if (!product.IsActive)
                throw new ArgumentException($"{product.Name} is no longer available. Remove it from your cart.");

            if (line.Quantity > product.Stock)
                throw new ArgumentException($"Only {product.Stock} in stock for {product.Name}.");
        }

        // 6) Build the order and snapshot discounted unit prices
        Order order = new Order
        {
            OrderNumber = CreateOrderNumber(),
            UserId = userId,
            ShippingAddress = shippingAddress,
            ContactPhone = contactPhone,
            Status = OrderStatus.Pending,
            PaymentMethod = paymentMethod,
            PaymentStatus = PaymentStatuses.Unpaid
        };

        foreach (CartItem line in cartLines)
        {
            Product product = line.Product!;
            decimal unitPrice = ProductPricing.GetEffectivePrice(product.Price, product.DiscountPrice);

            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = unitPrice,
                Quantity = line.Quantity,
                Subtotal = unitPrice * line.Quantity
            });

            product.Stock -= line.Quantity;
        }

        order.TotalAmount = order.Items.Sum(i => i.Subtotal);

        if (input.SaveAddress && user != null)
        {
            user.Address = shippingAddress;
        }

        // 7) Transaction: save order + items + lower stock + optional saved address, clear cart, commit
        await _orderRepository.PlaceOrderAsync(order, cartLines);

        return OrderDto.From(order);
    }

    public async Task<OrderDto?> PayAsync(int userId, int orderId, PayOrderDto input)
    {
        Order? order = await _orderRepository.GetByIdForUserTrackedAsync(orderId, userId);
        if (order == null)
            return null;

        if (order.Status == OrderStatus.Cancelled)
            throw new InvalidOperationException("Cancelled orders cannot be paid.");

        if (order.PaymentMethod != PaymentMethods.Card)
            throw new InvalidOperationException("Only card orders can be paid by card.");

        if (order.PaymentStatus == PaymentStatuses.Paid)
            throw new InvalidOperationException("This order has already been paid.");

        if (order.PaymentStatus == PaymentStatuses.Refunded)
            throw new InvalidOperationException("Refunded orders cannot be paid.");

        PaymentResult result = await _paymentService.ChargeAsync(order.TotalAmount, input);
        if (!result.Succeeded)
            throw new ArgumentException(result.ErrorMessage ?? "Payment failed. Please try again.");

        order.PaymentStatus = PaymentStatuses.Paid;
        order.PaymentReference = result.Reference;

        await _orderRepository.SaveChangesAsync();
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

        await CancelLoadedOrderAsync(order);
        return OrderDto.From(order);
    }

    public async Task<AdminOrderDto?> CancelForAdminAsync(int orderId)
    {
        Order? order = await _orderRepository.GetByIdForAdminWithProductsAsync(orderId);
        if (order == null)
            return null;

        await CancelLoadedOrderAsync(order);
        return AdminOrderDto.From(order);
    }

    private async Task CancelLoadedOrderAsync(Order order)
    {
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

        if (order.PaymentStatus == PaymentStatuses.Paid)
        {
            PaymentResult refund = await _paymentService.RefundAsync(order.PaymentReference, order.TotalAmount);
            if (!refund.Succeeded)
                throw new InvalidOperationException(refund.ErrorMessage ?? "Refund could not be processed. Please try again.");

            order.PaymentStatus = PaymentStatuses.Refunded;
        }

        await _orderRepository.CancelOrderAsync(order);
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

        if (nextStatus == OrderStatus.Shipped
            && order.PaymentMethod == PaymentMethods.Card
            && order.PaymentStatus != PaymentStatuses.Paid)
        {
            throw new InvalidOperationException("Cannot ship a card order until payment is completed.");
        }

        order.Status = nextStatus;

        // Cash-on-delivery is collected when delivered
        if (nextStatus == OrderStatus.Delivered
            && order.PaymentMethod == PaymentMethods.CashOnDelivery
            && order.PaymentStatus == PaymentStatuses.Unpaid)
        {
            order.PaymentStatus = PaymentStatuses.Paid;
        }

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