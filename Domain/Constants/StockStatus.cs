using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Constants;

public static class StockStatus
{
    public const string InStock = "InStock";
    public const string Low = "Low";
    public const string OutOfStock = "OutOfStock";

    public static string From(int stock, int lowThreshold)
    {
        if (stock <= 0)
            return OutOfStock;

        if (stock <= lowThreshold)
            return Low;

        return InStock;
    }
}
