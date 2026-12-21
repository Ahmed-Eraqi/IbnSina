using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Constants;

namespace Domain.Entities;

public class Order
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = "";
    public int UserId { get; set; }
    public User? User { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = OrderStatus.Pending;
    public decimal TotalAmount { get; set; }
    public string ShippingAddress { get; set; } = "";
    public string? ContactPhone { get; set; }
    public string PaymentMethod { get; set; } = PaymentMethods.CashOnDelivery;
    public string PaymentStatus { get; set; } = PaymentStatuses.Unpaid;
    public string? PaymentReference { get; set; }
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    public List<OrderItem> Items { get; set; } = new();
}
