namespace LegacyRenewalApp.interfaces;

public interface ITaxCalculator
{
    public decimal CalculateTax(decimal taxBase, string country);
}