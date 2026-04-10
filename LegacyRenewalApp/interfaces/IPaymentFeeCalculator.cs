namespace LegacyRenewalApp.interfaces;

public record PaymentFee(decimal Multiplier, string Note);

public interface IPaymentFeeCalculator
{
    public SupportFee CalculatePaymentFee(string paymentMethod);
}