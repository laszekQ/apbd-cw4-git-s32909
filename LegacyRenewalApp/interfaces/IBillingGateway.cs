namespace LegacyRenewalApp.interfaces;

public interface IBillingGateway
{
    public void SaveInvoice(RenewalInvoice invoice);
    public void SendEmail(string email, string fullname, string planCode, decimal amount);
}