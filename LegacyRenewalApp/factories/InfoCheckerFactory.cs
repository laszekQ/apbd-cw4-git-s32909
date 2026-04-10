using LegacyRenewalApp.interfaces;
using LegacyRenewalApp.policies;

namespace LegacyRenewalApp.factories;

public static class InfoCheckerFactory
{
    public static IInvoiceInfoChecker GetChecker()
    {
        return new InvoiceInfoChecker();
    }
}