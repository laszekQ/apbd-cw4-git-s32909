using System.Collections.Generic;
using LegacyRenewalApp.interfaces;

namespace LegacyRenewalApp.policies;

public class TaxCalculator : ITaxCalculator
{
    static Dictionary<string, decimal> _taxRates = new Dictionary<string, decimal>()
    {
        {"Poland", 0.23m},
        {"Germany", 0.19m},
        {"Czech Republic", 0.21m},
        {"Norway", 0.25m}
    };
    
    
    public decimal CalculateTax(decimal taxBase, string country)
    {
        decimal taxRate = 0.20m;

        if (_taxRates.ContainsKey(country))
            taxRate = _taxRates[country];
        
        return taxRate * taxBase;
    }
}