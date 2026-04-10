namespace LegacyRenewalApp.interfaces;

public interface IInvoiceInfoChecker
{
    public void Check(int customerId, string planCode, int seatCount, string paymentMethod);
    public void CheckCustomer(Customer customer);
    public decimal CheckInvoiceAmount(decimal invoiceAmount);
}