using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.DTOs;
using Application.Interfaces;

namespace Infrastructure.Payments;

public class FakePaymentService : IPaymentService
{
    public Task<PaymentResult> ChargeAsync(decimal amount, PayOrderDto card)
    {
        if (amount <= 0)
            return Task.FromResult(new PaymentResult(false, null, "Order amount must be greater than zero."));

        if (string.IsNullOrWhiteSpace(card.CardHolderName))
            return Task.FromResult(new PaymentResult(false, null, "Enter the name on the card."));

        // Remove spaces and dashes so "4242 4242 4242 4242" works cleanly
        string digits = new string(card.CardNumber.Where(c => c != ' ' && c != '-').ToArray());
        if (digits.Length < 13 || digits.Length > 19 || !digits.All(char.IsDigit))
            return Task.FromResult(new PaymentResult(false, null, "Enter a valid card number (13 to 19 digits)."));

        if (!IsExpiryValid(card.Expiry))
            return Task.FromResult(new PaymentResult(false, null, "Enter a valid, unexpired date in MM/YY format."));

        string cvv = card.Cvv.Trim();
        if ((cvv.Length != 3 && cvv.Length != 4) || !cvv.All(char.IsDigit))
            return Task.FromResult(new PaymentResult(false, null, "Enter a valid 3 or 4 digit CVV."));

        // Simulated decline trigger so you can test payment failure in Swagger and Flutter
        if (digits.EndsWith("0000"))
            return Task.FromResult(new PaymentResult(false, null, "Card was declined. Please try another card."));

        string code = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpperInvariant();
        string reference = $"FAKE-{code}";

        return Task.FromResult(new PaymentResult(true, reference, null));
    }

    public Task<PaymentResult> RefundAsync(string? paymentReference, decimal amount)
    {
        return Task.FromResult(new PaymentResult(true, paymentReference, null));
    }

    private static bool IsExpiryValid(string expiry)
    {
        string[] parts = expiry.Replace(" ", "").Split('/');
        if (parts.Length != 2)
            return false;

        if (!int.TryParse(parts[0], out int month) || month < 1 || month > 12)
            return false;

        if (parts[1].Length != 2 && parts[1].Length != 4)
            return false;

        if (!int.TryParse(parts[1], out int year))
            return false;

        if (parts[1].Length == 2)
            year += 2000;

        DateTime now = DateTime.UtcNow;
        // A card expiring in 12/26 stays valid through the end of December 2026
        return year > now.Year || (year == now.Year && month >= now.Month);
    }
}