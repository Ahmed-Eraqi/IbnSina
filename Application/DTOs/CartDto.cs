using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs;

public record CartDto(List<CartItemDto> Items, decimal TotalAmount, int ItemCount, bool CanCheckout);
