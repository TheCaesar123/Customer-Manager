using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomerManager.Data;

namespace CustomerManager.Models
{
    public class InstallmentPurchase
    {
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string BrojTelefona { get; set; }
        public DateTime DatumKupovine { get; set; }
        public string Artikal { get; set; }
        public decimal Cena { get; set; }
        public int BrojRata { get; set; }
        public int PlaceneRate { get; set; }
        public decimal UplacenoUkupno { get; set; }
        public decimal IznosRate => BrojRata > 0 ? Math.Round(Cena / BrojRata, 2) : 0;
        public int PreostaloRata => BrojRata - PlaceneRate;
        public decimal UkupnoPreostalo => Cena - UplacenoUkupno;
        public List<InstallmentPayment> Uplate { get; set; } = new List<InstallmentPayment>();

    }
}
