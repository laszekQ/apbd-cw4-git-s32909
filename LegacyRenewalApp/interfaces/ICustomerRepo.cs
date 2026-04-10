namespace LegacyRenewalApp.interfaces;

public interface ICustomerRepo
{
    public Customer GetById(int customerId);
}