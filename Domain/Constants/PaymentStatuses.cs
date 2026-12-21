using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Constants;

public static class PaymentStatuses
{
    public const string Unpaid = "Unpaid";
    public const string Paid = "Paid";
    public const string Refunded = "Refunded";

    public static bool IsValid(string status)
    {
        return status == Unpaid
            || status == Paid
            || status == Refunded;
    }
}
