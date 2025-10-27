using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain
{
    public class WorkOrder
    {
        public int Id { get; init; }
        public Talep Talep { get; init; }
        public Usta AssignedUsta { get; init; }
        public DateTime ScheduledAt { get; init; }
        public decimal Fiyat { get; set; }
        public Route RouteStop { get; init; }
    }
}
