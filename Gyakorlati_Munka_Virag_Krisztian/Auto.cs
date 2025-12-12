using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyakorlati_Munka_Virag_Krisztian
{
    class Auto
    {
        public Auto(string marka, string tipus, int gyartasiEv, int uzemanyagFogyasztas, int megtettKilometer)
        {
            Marka = marka;
            Tipus = tipus;
            GyartasiEv = gyartasiEv;
            UzemanyagFogyasztas = uzemanyagFogyasztas;
            MegtettKilometer = megtettKilometer;
        }

        public string Marka { get; set; }
        public string Tipus { get; set; }
        public int GyartasiEv { get; set; }
        public int UzemanyagFogyasztas { get; set; }
        public int MegtettKilometer { get; set; }

        public int Eletkor()
        {
            return DateTime.Now.Year - GyartasiEv;
        }
    }

}
