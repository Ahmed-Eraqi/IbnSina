using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class CartService
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public CartService(ICartRepository cartRepository, IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public async Task<CartDto> GetCartAsync(int userId)
    {
        List<CartItem> items = await _cartRepository.GetByUserAsync(userId);
        List<CartItemDto> lines = items.Select(ToItemDto).ToList();

        decimal total = lines.Where(l => l.IsAvailable).Sum(l => l.LineTotal);
        decimal totalSavings = lines
            .Where(l => l.IsAvailable && l.OriginalUnitPrice.HasValue)
            .Sum(l => (l.OriginalUnitPrice!.Value - l.UnitPrice) * l.Quantity);
        int itemCount = lines.Sum(l => l.Quantity);
        bool canCheckout = lines.Count > 0 && lines.All(l => l.IsAvailable && l.Quantity <= l.Stock);

        return new CartDto(lines, total, totalSavings, itemCount, canCheckout);
    }

    public async Task<CartItemDto?> AddAsync(int userId, AddToCartDto input)
    {
        Product? product = await _productRepository.GetActiveByIdAsync(input.ProductId);
        if (product == null)
            return null;

        CartItem? item = await _cartRepository.GetByUserAndProductAsync(userId, product.Id);
        int newQuantity = (item?.Quantity ?? 0) + input.Quantity;
        CheckStock(product, newQuantity);

        if (item == null)
        {
            item = new CartItem
            {
                UserId = userId,
                ProductId = product.Id,
                Quantity = newQuantity
            };
            await _cartRepository.AddAsync(item);
        }
        else
        {
            item.Quantity = newQuantity;
            await _cartRepository.SaveChangesAsync();
        }

        item.Product = product;
        return ToItemDto(item);
    }

    public async Task<CartItemDto?> UpdateAsync(int userId, int itemId, int quantity)
    {
        CartItem? item = await _cartRepository.GetByIdForUserAsync(itemId, userId);
        if (item == null)
            return null;

        if (!item.Product!.IsActive)
            throw new ArgumentException($"{item.Product.Name} is no longer available. Remove it from your cart.");

        CheckStock(item.Product!, quantity);

        item.Quantity = quantity;
        await _cartRepository.SaveChangesAsync();
        return ToItemDto(item);
    }

    public async Task<bool> RemoveAsync(int userId, int itemId)
    {
        CartItem? item = await _cartRepository.GetByIdForUserAsync(itemId, userId);
        if (item == null)
            return false;

        await _cartRepository.RemoveAsync(item);
        return true;
    }

    public async Task ClearAsync(int userId)
    {
        await _cartRepository.RemoveAllForUserAsync(userId);
    }

    private static void CheckStock(Product product, int quantity)
    {
        if (quantity > product.Stock)
            throw new ArgumentException($"Only {product.Stock} in stock for {product.Name}.");
    }

    private static CartItemDto ToItemDto(CartItem item)
    {
        Product product = item.Product!;
        bool isAvailable = product.IsActive && product.Stock > 0;
        decimal unitPrice = ProductPricing.GetEffectivePrice(product.Price, product.DiscountPrice);

        return new CartItemDto(
            item.Id,
            item.ProductId,
            product.Name,
            unitPrice,
            ProductPricing.GetOriginalPrice(product.Price, product.DiscountPrice),
            ProductPricing.GetDiscountPercent(product.Price, product.DiscountPrice),
            item.Quantity,
            unitPrice * item.Quantity,
            product.ImageUrl,
            product.Stock,
            isAvailable);
    }
}