using System;
using LegacyRenewalApp.interfaces;

namespace LegacyRenewalApp.policies;

public class InvoiceInfoChecker : IInvoiceInfoChecker
{
    private const decimal MinimumInvoiceAmount = 500m;

    public void Check(int customerId, string planCode, int seatCount, string paymentMethod)
    {
        if (customerId <= 0)
        {
            throw new ArgumentException("Customer id must be positive");
        }

        if (string.IsNullOrWhiteSpace(planCode))
        {
            throw new ArgumentException("Plan code is required");
        }

        if (seatCount <= 0)
        {
            throw new ArgumentException("Seat count must be positive");
        }

        if (string.IsNullOrWhiteSpace(paymentMethod))
        {
            throw new ArgumentException("Payment method is required");
        }
    }

    public void CheckCustomer(Customer customer)
    {
        if (customer == null)
            throw new InvalidOperationException("Inactive customers cannot renew subscriptions");
    }

    public decimal CheckInvoiceAmount(decimal invoiceAmount)
    {
        if (invoiceAmount < MinimumInvoiceAmount)
            return MinimumInvoiceAmount;
        return invoiceAmount;
    }
}