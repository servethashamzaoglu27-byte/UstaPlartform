using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain
{
    public class Schedule
    {
        private readonly Dictionary<DateOnly, List<WorkOrder>> _gorevler = new();

        public void Add(WorkOrder workOrder)
        {
            var tarih = DateOnly.FromDateTime(workOrder.ScheduledAt.Date);
            if (!_gorevler.ContainsKey(tarih))
                _gorevler[tarih] = new List<WorkOrder>();
            _gorevler[tarih].Add(workOrder);
        }

        public List<WorkOrder> this[DateOnly tarih]
        {
            get
            {
                if (_gorevler.ContainsKey(tarih))
                    return _gorevler[tarih];
                return new List<WorkOrder>();
            }
        }
    }
}
