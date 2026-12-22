using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces;

public interface IProductRepository
{
    Task<PagedResult<Product>> GetActivePageAsync(string? search, int? categoryId, int page, int pageSize);
    Task<PagedResult<Product>> GetAdminPageAsync(string? search, int? categoryId, bool? isActive, int page, int pageSize);
    Task<List<Product>> GetLowStockAsync(int lowThreshold);
    Task<Product?> GetActiveByIdAsync(int id);
    Task<Product?> GetByIdAsync(int id);
    Task AddAsync(Product product);
    Task SaveChangesAsync();
}
