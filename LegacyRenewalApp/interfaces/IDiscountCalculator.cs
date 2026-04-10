namespace LegacyRenewalApp.interfaces;
public record Discount(decimal DiscountAmount, string Note);

public interface IDiscountCalculator
{
    public Discount CalculateSegmentDiscount(decimal baseAmount, string segment, bool edu);
    public Discount CalculateLoyaltyDiscount(decimal baseAmount, int years);
    public Discount CalculateTeamDiscount(decimal baseAmount, int seatCount);
    public Discount CalculateLoyaltyPoints(bool useLoyalty, int points);
    public Discount CalculateDiscountSubtotal(decimal baseAmount, decimal discountAmount);
}