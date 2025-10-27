using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UstaPlatform.Domain;

namespace UstaPlatform.Pricing
{
    public interface IPricingRule
    {
        decimal Apply(decimal currentPrice, WorkOrder order);
        string Name { get; }
    }
}
