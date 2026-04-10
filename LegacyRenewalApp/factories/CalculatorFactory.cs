using LegacyRenewalApp.interfaces;
using LegacyRenewalApp.policies;

namespace LegacyRenewalApp.factories;

public class CalculatorFactory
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
}