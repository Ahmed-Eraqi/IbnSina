using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs; 
public class CheckoutDto
{
    [Required, StringLength(300, MinimumLength = 5)]
    public string ShippingAddress { get; set; } = "";
}
