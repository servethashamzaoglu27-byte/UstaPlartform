using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UstaPlatform.Domain;

namespace UstaPlatform.Pricing
{
    public class WeekendRule : IPricingRule
    {
        public string Name => "WeekendRule";

        public decimal Apply(decimal currentPrice, WorkOrder order)
        {
            var day = order.ScheduledAt.DayOfWeek;
            if (day == DayOfWeek.Saturday || day == DayOfWeek.Sunday)
                return currentPrice * 1.2m; // %20 zam
            return currentPrice;
        }
    }
}
