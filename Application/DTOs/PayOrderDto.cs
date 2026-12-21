using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class PayOrderDto
{
    [Required, StringLength(100)]
    public string CardHolderName { get; set; } = "";

    [Required, StringLength(25)]
    public string CardNumber { get; set; } = "";

    [Required, StringLength(7)]
    public string Expiry { get; set; } = "";

    [Required, StringLength(4, MinimumLength = 3)]
    public string Cvv { get; set; } = "";
}
