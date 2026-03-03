using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace celloveszetCLI
{
    public class Cellovo
    {
        public string Nev { get; private set; }
        public int ElsoLoves { get; private set; }
        public int MasodikLoves { get; private set; }
        public int HarmadikLoves { get; private set; }
        public int NegyedikLoves { get; private set; }

        public Cellovo(string nev, int elsoLoves, int masodikLoves, int harmadikLoves, int negyedikLoves)
        {
            Nev = nev;
            ElsoLoves = elsoLoves;
            MasodikLoves = masodikLoves;
            HarmadikLoves = harmadikLoves;
            NegyedikLoves = negyedikLoves;
        }

        public Cellovo(string sor)
        {
            string[] adatok = sor.Split(';');
            Nev = adatok[0];
            ElsoLoves = int.Parse(adatok[1]);
            MasodikLoves = int.Parse(adatok[2]);
            HarmadikLoves = int.Parse(adatok[3]);
            NegyedikLoves = int.Parse(adatok[4]);   
        }

        public int Legnagyobb()
        {
            List<int> lovesek = new()
            {
                ElsoLoves, MasodikLoves, HarmadikLoves, NegyedikLoves
            };
            return lovesek.Max();
        }

        public override string ToString()
        {
            return $"{Nev} {ElsoLoves} {MasodikLoves} {HarmadikLoves} {NegyedikLoves}";
        }
    }
}
