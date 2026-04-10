using LegacyRenewalApp.interfaces;
using LegacyRenewalApp.wrappers;

namespace LegacyRenewalApp.factories;

public class BillingGatewayFactory
{
    public static IBillingGateway GetBillingGateway()
    {
        return new BillingGatewayWrapper();
    }
}