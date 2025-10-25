using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerManager.Data
{
    public class InstallmentPayment
    {
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string Artikal { get; set; }
        public DateTime DatumKupovine { get; set; }
        public decimal IznosUplate { get; set; }
        public DateTime DatumUplate { get; set; }
        public string Zaposleni { get; set; }
    }
}
