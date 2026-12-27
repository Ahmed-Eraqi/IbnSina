using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Constants;

public static class BannerActionTypes
{
    public const string None = "None";
    public const string Category = "Category";
    public const string Product = "Product";

    public static bool IsValid(string actionType)
    {
        return actionType == None
            || actionType == Category
            || actionType == Product;
    }
}
