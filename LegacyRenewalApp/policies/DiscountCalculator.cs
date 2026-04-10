using System.Collections.Generic;
using LegacyRenewalApp.interfaces;

namespace LegacyRenewalApp.policies;

public class DiscountCalculator : IDiscountCalculator
{
    private readonly Dictionary<string, Discount> _segmentDiscounts = new Dictionary<string, Discount>()
    {
        {"Silver", new Discount(DiscountAmount:0.05m, Note:"silver discount; ")},
        {"Gold", new Discount(DiscountAmount:0.10m, Note:"gold discount; ")},
        {"Platinum", new Discount(DiscountAmount:0.15m, Note:"platinum discount; ")},
        {"Education", new Discount(DiscountAmount:0.20m, Note:"education discount; ")},
    };

    private readonly SortedDictionary<int, Discount> _loyaltyDiscounts = new SortedDictionary<int, Discount>()
    {
        {2, new Discount(0.03m, "basic loyalty discount; ")},
        {5, new Discount(0.07m, "long-term loyalty discount; ")},
    };
    
    private readonly SortedDictionary<int, Discount> _seatDiscounts = new SortedDictionary<int, Discount>()
    {
        {10, new Discount(0.04m, "small team discount; ")},
        {20, new Discount(0.08m, "medium team discount; ")},
        {50, new Discount(0.12m, "large team discount; ")},
    };
    
    private const int PointsLimit = 200;
    private const decimal MinimalDiscountedSubtotal = 300m;
    
    public Discount CalculateSegmentDiscount(decimal baseAmount, string segment, bool edu)
    {
        if (_segmentDiscounts.ContainsKey(segment) && ((segment == "Education" && edu) || segment != "Education"))
            return new Discount(_segmentDiscounts[segment].DiscountAmount * baseAmount, _segmentDiscounts[segment].Note);
        return new Discount(0, "");
    }

    public Discount CalculateLoyaltyDiscount(decimal baseAmount, int years)
    {
        decimal discountAmount = 0m;
        string notes = string.Empty;
        
        Discount discount = null;
        foreach (int k in _loyaltyDiscounts.Keys)
            if (k <= years)
                discount = _loyaltyDiscounts[k];
            else
                break;
        if (discount != null)
        {
            discountAmount += baseAmount * discount.DiscountAmount;
            notes += discount.Note;
        }
        
        return new Discount(discountAmount, notes);
    }

    public Discount CalculateTeamDiscount(decimal baseAmount, int seatCount)
    {
        Discount discount = null;
        
        foreach (int k in _seatDiscounts.Keys)
            if (k <= seatCount)
                discount = _seatDiscounts[k];
            else
                break;
        
        if (discount != null)
        {
            return new Discount(discount.DiscountAmount * baseAmount, discount.Note);
        }
        
        return new Discount(0, "");
    }

    public Discount CalculateLoyaltyPoints(bool useLoyalty, int points)
    {
        if (useLoyalty && points > 0)
        {
            int pointsToUse = points > PointsLimit ? PointsLimit : points;
            return new Discount(pointsToUse, $"loyalty points used: {pointsToUse}; ");
        }
        return new Discount(0, "");
    }

    public Discount CalculateDiscountSubtotal(decimal baseAmount, decimal discountAmount)
    {
        string note = "";
        decimal subtotalAfterDiscount = baseAmount - discountAmount;
        if (subtotalAfterDiscount < 300m)
        {
            subtotalAfterDiscount = 300m;
            note = "minimum discounted subtotal applied; ";
        }
        return new Discount(subtotalAfterDiscount, note);
    }
}