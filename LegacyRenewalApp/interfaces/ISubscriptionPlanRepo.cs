namespace LegacyRenewalApp.interfaces;

public interface ISubscriptionPlanRepo
{
    public SubscriptionPlan GetByCode(string code);
}