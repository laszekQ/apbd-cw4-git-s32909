using LegacyRenewalApp.interfaces;
using LegacyRenewalApp.policies;

namespace LegacyRenewalApp.factories;

public static class CalculatorFactory
{
    public static ITaxCalculator GetTaxCalculator()
    {
        return new TaxCalculator();
    }

    public static IDiscountCalculator GetDiscountCalculator()
    {
        return new DiscountCalculator();
    }

    public static ISupportFeeCalculator GetSupportFeeCalculator()
    {
        return new SupportFeeCalculator();
    }

    public static IPaymentFeeCalculator GetPaymentFeeCalculator()
    {
        return new PaymentFeeCalculator();
    }
}