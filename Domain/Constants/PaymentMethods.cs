using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Constants;

public static class PaymentMethods
{
    public const string CashOnDelivery = "CashOnDelivery";
    public const string Card = "Card";

    public static bool IsValid(string method)
    {
        return method == CashOnDelivery || method == Card;
    }
}
