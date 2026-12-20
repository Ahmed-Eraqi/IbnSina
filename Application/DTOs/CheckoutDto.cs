using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class CheckoutDto
{
    [StringLength(300)]
    public string? ShippingAddress { get; set; }

    public bool SaveAddress { get; set; }
}
