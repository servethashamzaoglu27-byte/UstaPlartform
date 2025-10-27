using UstaPlatform.Domain;
using UstaPlatform.Pricing;

namespace LoyaltyDiscountPlugin
{
    public class LoyaltyDiscountRule : IPricingRule
    {
        public string Name => "LoyaltyDiscountRule";

        public decimal Apply(decimal currentPrice, WorkOrder order)
        {
            if (order.AssignedUsta.Puan >= 4.5)
                return currentPrice * 0.9m; // %10 indirim
            return currentPrice;
        }
    }
}
