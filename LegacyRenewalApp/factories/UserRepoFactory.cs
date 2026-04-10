using LegacyRenewalApp.interfaces;

namespace LegacyRenewalApp.factories;

public class UserRepoFactory
{
    public static ICustomerRepo GetCustomerRepo()
    {
        return new CustomerRepository();
    }
}