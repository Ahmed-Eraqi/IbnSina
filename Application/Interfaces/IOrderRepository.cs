using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Entities;

namespace Application.Interfaces;

public interface IOrderRepository
{
    Task<List<Order>> GetByUserAsync(int userId);
    Task<Order?> GetByIdForUserAsync(int id, int userId);
    Task<Order?> GetByIdForUserTrackedAsync(int id, int userId);
    Task<Order?> GetByIdForUserWithProductsAsync(int id, int userId);
    Task<PagedResult<Order>> GetAllPageAsync(string? status, int page, int pageSize);
    Task<Order?> GetByIdForAdminAsync(int id);
    Task<Order?> GetByIdForAdminWithProductsAsync(int id);
    Task PlaceOrderAsync(Order order, List<CartItem> cartLines);
    Task CancelOrderAsync(Order order);
    Task SaveChangesAsync();
}