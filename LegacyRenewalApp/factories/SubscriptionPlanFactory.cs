using LegacyRenewalApp.interfaces;

namespace LegacyRenewalApp.factories;

public static class SubscriptionPlanFactory
{
    public static ISubscriptionPlanRepo GetSubscriptionPlanRepo()
    {
        return new SubscriptionPlanRepository();                                                                            
    }
}