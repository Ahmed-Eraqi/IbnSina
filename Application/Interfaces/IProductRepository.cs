using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Application.DTOs;

namespace Application.Interfaces
{
    public interface IProductRepository
    {
        Task<PagedResult<Product>> GetActivePageAsync(string? search, int? categoryId, int page, int pageSize);
        Task<Product?> GetActiveByIdAsync(int id);
        Task AddAsync(Product product);
        Task SaveChangesAsync();

    }
}
