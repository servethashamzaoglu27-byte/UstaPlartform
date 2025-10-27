using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain
{
    public class Route : IEnumerable<(int X, int Y)>
    {
        private readonly List<(int X, int Y)> _duraklar = new();

        public void Add(int x, int y)
        {
            _duraklar.Add((x, y));
        }

        public IEnumerator<(int X, int Y)> GetEnumerator() => _duraklar.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public override string ToString()
        {
            return string.Join(" -> ", _duraklar.Select(d => $"({d.X},{d.Y})"));
        }
    }
}
