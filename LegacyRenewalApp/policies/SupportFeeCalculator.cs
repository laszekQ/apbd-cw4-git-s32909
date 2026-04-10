using System.Collections.Generic;
using LegacyRenewalApp.interfaces;

namespace LegacyRenewalApp.policies;

public class SupportFeeCalculator : ISupportFeeCalculator
{
    private readonly Dictionary<string, decimal> _supportFees = new Dictionary<string, decimal>()
    {
        {"START", 250m},
        {"PRO", 400m},
        {"ENTERPRISE", 700m},
    };
    
    public SupportFee CalculateSupportFee(string planCode, bool premium)
    {
        decimal supportFee = 0m;
        string note = "";
        
        if (premium)
        {
            if(_supportFees.ContainsKey(planCode))
                supportFee = _supportFees[planCode];
            note = "premium support included; ";
        }
        
        return new SupportFee(supportFee, note);
    }
}