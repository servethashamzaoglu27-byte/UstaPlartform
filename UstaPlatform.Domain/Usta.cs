using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain
{
    public class Usta
    {
        public int Id { get; init; }
        public string Ad { get; init; }
        public string Uzmanlik { get; init; }
        public double Puan { get; init; }
        public int Yogunluk { get; set; }
    }
}
