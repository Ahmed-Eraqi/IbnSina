using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services;

public static class ProductPricing
{
    public static decimal GetEffectivePrice(decimal price, decimal? discountPrice)
    {
        return discountPrice ?? price;
    }

    public static decimal? GetOriginalPrice(decimal price, decimal? discountPrice)
    {
        return discountPrice.HasValue ? price : null;
    }

    public static int? GetDiscountPercent(decimal price, decimal? discountPrice)
    {
        if (!discountPrice.HasValue || price <= 0)
            return null;

        int percent = (int)Math.Round(
            ((price - discountPrice.Value) / price) * 100m,
            MidpointRounding.AwayFromZero);

        return percent > 0 ? percent : null;
    }

    public static void ValidateDiscount(decimal price, decimal? discountPrice)
    {
        if (!discountPrice.HasValue)
            return;

        if (discountPrice.Value <= 0)
            throw new ArgumentException("Discount price must be greater than 0.");

        if (discountPrice.Value >= price)
            throw new ArgumentException("Discount price must be less than the regular price.");
    }
}
