using Application.DTOs;
using Application.Interfaces;
using Application.Settings;
using Domain.Constants;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




namespace Application.Services;

public class ProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly InventorySettings _inventory;

    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        InventorySettings inventory)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _inventory = inventory;
    }

    public async Task<PagedResult<ProductListItemDto>> GetAllAsync(string? search, int? categoryId, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);   // nobody can ask for 100000 rows

        PagedResult<Product> result = await _productRepository.GetActivePageAsync(search, categoryId, page, pageSize);

        List<ProductListItemDto> items = result.Items.Select(ToListItem).ToList();
        return new PagedResult<ProductListItemDto>(items, result.Total, result.Page, result.PageSize);
    }

    public async Task<ProductDetailDto?> GetByIdAsync(int id)
    {
        Product? product = await _productRepository.GetActiveByIdAsync(id);
        if (product == null)
            return null;

        return ToDetail(product);
    }

    public async Task<ProductDetailDto> CreateAsync(ProductInputDto input)
    {
        Category category = await GetCategoryOrThrowAsync(input.CategoryId);

        Product product = new Product
        {
            Name = input.Name,
            Description = input.Description,
            Price = input.Price,
            Stock = input.Stock,
            ImageUrl = CleanImageUrl(input.ImageUrl),
            CategoryId = category.Id,
            Category = category,
            IsActive = true
        };

        await _productRepository.AddAsync(product);
        return ToDetail(product);
    }

    public async Task<ProductDetailDto?> UpdateAsync(int id, ProductUpdateDto input)
    {
        Product? product = await _productRepository.GetActiveByIdAsync(id);
        if (product == null)
            return null;

        Category category = await GetCategoryOrThrowAsync(input.CategoryId);

        product.Name = input.Name;
        product.Description = input.Description;
        product.Price = input.Price;
        product.ImageUrl = CleanImageUrl(input.ImageUrl);
        product.CategoryId = category.Id;
        product.Category = category;
        // Stock is NOT changed here. It gets its own admin endpoint later.

        await _productRepository.SaveChangesAsync();
        return ToDetail(product);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        Product? product = await _productRepository.GetActiveByIdAsync(id);
        if (product == null)
            return false;

        product.IsActive = false;   // soft delete: hide it, keep the row
        await _productRepository.SaveChangesAsync();
        return true;
    }

    private async Task<Category> GetCategoryOrThrowAsync(int categoryId)
    {
        Category? category = await _categoryRepository.GetByIdAsync(categoryId);
        if (category == null)
            throw new ArgumentException("This category does not exist.");

        return category;
    }

    // Empty text becomes null. Otherwise it must be a path (/images/...) or a web address.
    private static string? CleanImageUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return null;

        string cleaned = url.Trim();

        bool valid = cleaned.StartsWith("/")
            || cleaned.StartsWith("http://")
            || cleaned.StartsWith("https://");

        if (!valid)
            throw new ArgumentException("Image URL must start with / or http.");

        return cleaned;
    }

    private ProductListItemDto ToListItem(Product product)
    {
        return new ProductListItemDto(
            product.Id,
            product.Name,
            product.Price,
            product.Stock,
            product.Category?.Name ?? "",
            product.CategoryId,
            product.ImageUrl,
            StockStatus.From(product.Stock, _inventory.LowStockThreshold));
    }

    private ProductDetailDto ToDetail(Product product)
    {
        return new ProductDetailDto(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Stock,
            product.Category?.Name ?? "",
            product.CategoryId,
            product.ImageUrl,
            StockStatus.From(product.Stock, _inventory.LowStockThreshold));
    }
}

