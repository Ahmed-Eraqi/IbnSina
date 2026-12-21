using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Domain.Constants;

namespace Application.DTOs;

public class CheckoutDto
{
    [StringLength(300)]
    public string? ShippingAddress { get; set; }

    public bool SaveAddress { get; set; }

    [StringLength(30)]
    public string? ContactPhone { get; set; }

    [StringLength(20)]
    public string PaymentMethod { get; set; } = PaymentMethods.CashOnDelivery;
}
