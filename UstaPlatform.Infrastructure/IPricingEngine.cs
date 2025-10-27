using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UstaPlatform.Domain;

namespace UstaPlatform.Infrastructure
{
    public interface IPricingEngine
    {
        decimal Calculate(WorkOrder order);
        void LoadPlugins(string folder);
    }
}
