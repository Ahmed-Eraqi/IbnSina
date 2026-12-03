using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs;

public record OrderItemDto(int ProductId, String ProductName, decimal UnitPrice, int Quantity, decimal Subtotal);
