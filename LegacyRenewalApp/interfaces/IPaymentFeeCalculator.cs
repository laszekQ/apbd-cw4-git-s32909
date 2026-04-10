namespace LegacyRenewalApp.interfaces;

public record PaymentFee(decimal Multiplier, string Note);

public interface IPaymentFeeCalculator
{
    public PaymentFee CalculatePaymentFee(string paymentMethod);
}