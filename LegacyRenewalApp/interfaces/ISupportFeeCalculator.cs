
namespace LegacyRenewalApp.interfaces;
public record SupportFee(decimal Amount, string Note);

public interface ISupportFeeCalculator
{
    public SupportFee CalculateSupportFee(string planCode, bool premium);
}