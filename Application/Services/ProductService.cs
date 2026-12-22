using Application.DTOs;
using Application.Interfaces;
using Application.Settings;
using Domain.Constants;
using Domain.Entities;

namespace Application.Services;

public class ProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly InventorySettings _inventory;
    private readonly ValidationService _validationService;

    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        InventorySettings inventory,
        ValidationService validationService)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _inventory = inventory;
        _validationService = validationService;
    }

    public async Task<PagedResult<ProductListItemDto>> GetAllAsync(string? search, int? categoryId, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);

        PagedResult<Product> result = await _productRepository.GetActivePageAsync(search, categoryId, page, pageSize);

        List<ProductListItemDto> items = result.Items.Select(ToListItem).ToList();
        return new PagedResult<ProductListItemDto>(items, result.Total, result.Page, result.PageSize);
    }

    public async Task<PagedResult<AdminProductDto>> GetAllForAdminAsync(
        string? search, int? categoryId, bool? isActive, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);

        PagedResult<Product> result = await _productRepository.GetAdminPageAsync(search, categoryId, isActive, page, pageSize);

        List<AdminProductDto> items = result.Items.Select(ToAdminDto).ToList();
        return new PagedResult<AdminProductDto>(items, result.Total, result.Page, result.PageSize);
    }

    public async Task<List<AdminProductDto>> GetLowStockAsync()
    {
        List<Product> products = await _productRepository.GetLowStockAsync(_inventory.LowStockThreshold);
        return products.Select(ToAdminDto).ToList();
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
        ProductPricing.ValidateDiscount(input.Price, input.DiscountPrice);
        Category category = await GetCategoryOrThrowAsync(input.CategoryId);

        Product product = new Product
        {
            Name = input.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(input.Description) ? null : input.Description.Trim(),
            Price = input.Price,
            DiscountPrice = input.DiscountPrice,
            Stock = input.Stock,
            ImageUrl = _validationService.CleanImageUrl(input.ImageUrl),
            CategoryId = category.Id,
            Category = category,
            IsActive = true
        };

        await _productRepository.AddAsync(product);
        return ToDetail(product);
    }

    public async Task<ProductDetailDto?> UpdateAsync(int id, ProductUpdateDto input)
    {
        ProductPricing.ValidateDiscount(input.Price, input.DiscountPrice);

        // Uses GetByIdAsync so admins can edit hidden products too
        Product? product = await _productRepository.GetByIdAsync(id);
        if (product == null)
            return null;

        Category category = await GetCategoryOrThrowAsync(input.CategoryId);

        product.Name = input.Name.Trim();
        product.Description = string.IsNullOrWhiteSpace(input.Description) ? null : input.Description.Trim();
        product.Price = input.Price;
        product.DiscountPrice = input.DiscountPrice;
        product.ImageUrl = _validationService.CleanImageUrl(input.ImageUrl);
        product.CategoryId = category.Id;
        product.Category = category;
        // Stock is NOT changed here. It uses PUT /api/admin/products/{id}/stock.

        await _productRepository.SaveChangesAsync();
        return ToDetail(product);
    }

    public async Task<ProductDetailDto?> UpdateStockAsync(int id, int stock)
    {
        if (stock < 0)
            throw new ArgumentException("Stock cannot be negative.");

        Product? product = await _productRepository.GetByIdAsync(id);
        if (product == null)
            return null;

        product.Stock = stock;
        await _productRepository.SaveChangesAsync();
        return ToDetail(product);
    }

    public async Task<AdminProductDto?> UpdateVisibilityAsync(int id, bool isActive)
    {
        Product? product = await _productRepository.GetByIdAsync(id);
        if (product == null)
            return null;

        product.IsActive = isActive;
        await _productRepository.SaveChangesAsync();
        return ToAdminDto(product);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        Product? product = await _productRepository.GetActiveByIdAsync(id);
        if (product == null)
            return false;

        product.IsActive = false;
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

    private ProductListItemDto ToListItem(Product product)
    {
        return new ProductListItemDto(
            product.Id,
            product.Name,
            ProductPricing.GetEffectivePrice(product.Price, product.DiscountPrice),
            ProductPricing.GetOriginalPrice(product.Price, product.DiscountPrice),
            ProductPricing.GetDiscountPercent(product.Price, product.DiscountPrice),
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
            ProductPricing.GetEffectivePrice(product.Price, product.DiscountPrice),
            ProductPricing.GetOriginalPrice(product.Price, product.DiscountPrice),
            ProductPricing.GetDiscountPercent(product.Price, product.DiscountPrice),
            product.Stock,
            product.Category?.Name ?? "",
            product.CategoryId,
            product.ImageUrl,
            StockStatus.From(product.Stock, _inventory.LowStockThreshold));
    }

    private AdminProductDto ToAdminDto(Product product)
    {
        return new AdminProductDto(
            product.Id,
            product.Name,
            product.Description,
            ProductPricing.GetEffectivePrice(product.Price, product.DiscountPrice),
            ProductPricing.GetOriginalPrice(product.Price, product.DiscountPrice),
            ProductPricing.GetDiscountPercent(product.Price, product.DiscountPrice),
            product.Stock,
            product.Category?.Name ?? "",
            product.CategoryId,
            product.ImageUrl,
            StockStatus.From(product.Stock, _inventory.LowStockThreshold),
            product.IsActive);
    }
}

