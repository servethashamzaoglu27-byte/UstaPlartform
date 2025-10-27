using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UstaPlatform.Domain
{
    public class Talep
    {
        public int Id { get; init; }
        public int VatandasId { get; init; }
        public string Aciklama { get; init; }
        public DateOnly IstenenTarih { get; init; }
        public decimal BasePrice { get; init; }
    }
}
