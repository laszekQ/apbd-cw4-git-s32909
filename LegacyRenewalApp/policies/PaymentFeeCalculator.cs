using System;
using System.Collections.Generic;
using LegacyRenewalApp.interfaces;

namespace LegacyRenewalApp.policies;

public class PaymentFeeCalculator : IPaymentFeeCalculator
{
    Dictionary<string, PaymentFee> _paymentFees = new Dictionary<string, PaymentFee>()
    {
        { "CARD", new PaymentFee(0.02m, "card payment fee; ") },
        { "BANK_TRANSFER", new PaymentFee(0.01m, "bank transfer fee; ") },
        { "PAYPAL", new PaymentFee(0.035m, "paypal fee; ") },
        { "INVOICE", new PaymentFee(0m,  "invoice payment; ") },
    };
    
    public PaymentFee CalculatePaymentFee(string paymentMethod)
    {
        if (_paymentFees.ContainsKey(paymentMethod))
            return _paymentFees[paymentMethod];
        throw new ArgumentException("Unsupported payment method");
    }
}