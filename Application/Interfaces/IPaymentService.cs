using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces;

public record PaymentResult(bool Succeeded, string? Reference, string? ErrorMessage);

public interface IPaymentService
{
    Task<PaymentResult> ChargeAsync(decimal amount, PayOrderDto card);
    Task<PaymentResult> RefundAsync(string? paymentReference, decimal amount);
}
