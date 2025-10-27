using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UstaPlatform.Domain;

namespace UstaPlatform.Pricing
{
    public class EmergencyRule : IPricingRule
    {
        public string Name => "EmergencyRule";

        public decimal Apply(decimal currentPrice, WorkOrder order)
        {
            if (order.Talep.Aciklama.ToLower().Contains("acil"))
                return currentPrice + 50m;
            return currentPrice;
        }
    }
}
