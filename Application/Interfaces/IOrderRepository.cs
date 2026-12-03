using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces;

public interface IOrderRepository
{
    Task<List<Order>> GetByUserAsync(int userId);
    Task<Order?> GetByIdForUserAsync(int id, int userId);
    Task PlaceOrderAsync(Order order, List<CartItem> cartLines);
}
