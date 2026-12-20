using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class UpdateStockDto
{
    [Range(0, int.MaxValue)]
    public int Stock { get; set; }
}
