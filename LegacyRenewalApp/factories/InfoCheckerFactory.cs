using LegacyRenewalApp.interfaces;
using LegacyRenewalApp.policies;

namespace LegacyRenewalApp.factories;

public class InfoCheckerFactory
{
    public static IInvoiceInfoChecker GetChecker()
    {
        return new InvoiceInfoChecker();
    }
}