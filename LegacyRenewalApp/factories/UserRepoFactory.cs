using LegacyRenewalApp.interfaces;

namespace LegacyRenewalApp.factories;

public static class UserRepoFactory
{
    public static ICustomerRepo GetCustomerRepo()
    {
        return new CustomerRepository();
    }
}