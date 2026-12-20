using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces;

public interface IProductRepository
{
    Task<PagedResult<Product>> GetActivePageAsync(string? search, int? categoryId, int page, int pageSize);
    Task<Product?> GetActiveByIdAsync(int id);
    Task<Product?> GetByIdAsync(int id);
    Task AddAsync(Product product);
    Task SaveChangesAsync();
}
