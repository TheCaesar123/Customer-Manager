using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerManager.Models
{
    public class PaidInstallment
    {
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public DateTime DatumKupovine { get; set; }
        public string Artikal { get; set; }
        public decimal Cena { get; set; }
        public int BrojRata { get; set; }
        public int PlaceneRate { get; set; }
        public DateTime DatumPlacanja { get; set; }
        public string Zaposleni { get; set; }
    }
}
