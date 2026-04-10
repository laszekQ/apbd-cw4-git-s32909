using LegacyRenewalApp.interfaces;

namespace LegacyRenewalApp.wrappers;

public class BillingGatewayWrapper : IBillingGateway
{
    public void SaveInvoice(RenewalInvoice invoice)
    {
        LegacyBillingGateway.SaveInvoice(invoice);
    }

    public void SendEmail(string email, string fullname, string planCode, decimal amount)
    {
        if (!string.IsNullOrWhiteSpace(email))
        {
            string subject = "Subscription renewal invoice";
            string body =
                $"Hello {fullname}, your renewal for plan {planCode} " +
                $"has been prepared. Final amount: {amount:F2}.";
            LegacyBillingGateway.SendEmail(email, subject, body);
        }
    }
}