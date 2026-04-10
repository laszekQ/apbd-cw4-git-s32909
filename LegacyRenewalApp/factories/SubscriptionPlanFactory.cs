using LegacyRenewalApp.interfaces;

namespace LegacyRenewalApp.factories;

public class SubscriptionPlanFactory
{
    public static ISubscriptionPlanRepo GetSubscriptionPlanRepo()
    {
        return new SubscriptionPlanRepository();                                                                            
    }
}