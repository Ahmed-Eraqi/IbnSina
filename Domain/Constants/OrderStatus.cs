using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Constants;

public static class OrderStatus
{
    public const string Pending = "Pending";
    public const string Shipped = "Shipped";
    public const string Delivered = "Delivered";
    public const string Cancelled = "Cancelled";

    public static bool IsValid(string status)
    {
        return status == Pending
            || status == Shipped
            || status == Delivered
            || status == Cancelled;
    }

    // Forward-only workflow for admins: Pending -> Shipped -> Delivered
    public static bool CanAdvance(string currentStatus, string nextStatus)
    {
        return (currentStatus == Pending && nextStatus == Shipped)
            || (currentStatus == Shipped && nextStatus == Delivered);
    }
}
