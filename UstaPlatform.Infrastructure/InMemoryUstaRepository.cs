using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UstaPlatform.Domain;

namespace UstaPlatform.Infrastructure
{
    public class InMemoryUstaRepository
    {
        private readonly List<Usta> _ustalar = new();

        public void Add(Usta usta) => _ustalar.Add(usta);

        public Usta GetEnAzYogunUsta(string uzmanlik)
        {
            return _ustalar
                .Where(u => u.Uzmanlik == uzmanlik)
                .OrderBy(u => u.Yogunluk)
                .FirstOrDefault();
        }
    }
}