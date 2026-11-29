using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;

namespace Application.Interfaces;

public interface ICartRepository
{
    Task<List<CartItem>> GetByUserAsync(int userId);
    Task<CartItem?> GetByIdForUserAsync(int id, int userId);
    Task<CartItem?> GetByUserAndProductAsync(int userId, int productId);
    Task AddAsync(CartItem item);
    Task RemoveAsync(CartItem item);
    Task RemoveAllForUserAsync(int userId);
    Task SaveChangesAsync();
}
