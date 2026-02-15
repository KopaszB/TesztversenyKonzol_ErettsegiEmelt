using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TesztversenyKonzol
{
    internal class Teszt 
    {
        public Teszt(string versenyzoKod, string valasz, int pontszam)
        {
            VersenyzoKod = versenyzoKod;
            Valasz = valasz;
            Pontszam = pontszam;
        }

        public string VersenyzoKod { get; set; }
        public string Valasz { get; set; }
        public int Pontszam { get; set; }
    }
    
}
