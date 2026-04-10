using LegacyRenewalApp.policies;

namespace LegacyRenewalApp.interfaces;

public interface IDiscountCalculator
{
    public Discount CalculateSegmentDiscount(decimal baseAmount, string segment, bool edu);
    public Discount CalculateLoyaltyDiscount(decimal baseAmount, int years, bool useLoyalty, int points);
    public Discount CalculateTeamDiscount(decimal baseAmount, int seatCount);
    public Discount CalculateDiscountSubtotal(decimal baseAmount, decimal discountAmount);
}