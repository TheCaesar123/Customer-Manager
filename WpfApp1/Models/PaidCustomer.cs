using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerManager.Models
{
    public class PaidCustomer
    {
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public decimal Dug { get; set; }
        public System.DateTime DatumZaduzenja { get; set; }
        public System.DateTime DatumPlacanja { get; set; }
        public string Zaposleni { get; set; }
    }
}
