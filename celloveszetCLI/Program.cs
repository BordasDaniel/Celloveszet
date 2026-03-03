namespace celloveszetCLI
{
    public class Program
    {
        // A cellovok listája, amely a beolvasott adatokat tárolja
        public static List<Cellovo> cellovok = [];


        // Beolvasás a lovesek.csv fájlból, és a cellovok listájának feltöltése
        public static void Beolvas()
        {
            try
            {
                using (StreamReader sr = new("lovesek.csv"))
                {
                    while (!sr.EndOfStream)
                    {
                        cellovok.Add(new(sr.ReadLine()));
                    }
                    Console.WriteLine("Sikeres beolvasás!");
                }

            } catch(Exception ex)
            {
                Console.WriteLine($"Sikertelen beolvasás: {ex.Message}");
            }
        }

        // Kiírja minden cellovok nevét és legnagyobb találatát
        static void KiirLegnagyobbat()
        {
            cellovok.ForEach(c => Console.WriteLine($"{c.Nev} {c.Legnagyobb()}"));
        }

        // Megkeresi a legnagyobb találatot lövő cellovot, és kiírja az eredményeit
        static void LegnagyobbOsszes()
        {
            Cellovo max = cellovok[0];

            foreach(var cellovo in cellovok)
            {
                if (cellovo.Legnagyobb() > max.Legnagyobb())
                {
                    max = cellovo;
                }
            }

            Console.WriteLine($"A legnagyobb találatot lövő eredményei: {max}");
        }

        // Megkeresi a leggyengébb átlagot lövő cellovot, és kiírja az eredményeit
        static void LeggyengebbAtlag()
        {
            Cellovo min = cellovok[0];
            int minAtlag = (min.ElsoLoves + min.MasodikLoves + min.HarmadikLoves + min.NegyedikLoves) / 4;

            foreach (Cellovo cellovo in cellovok)
            {
                int atlag = (cellovo.ElsoLoves + cellovo.MasodikLoves + cellovo.HarmadikLoves + cellovo.NegyedikLoves) / 4;

                if (atlag < minAtlag)
                {
                    min = cellovo;
                    minAtlag = atlag;
                }
            }
            Console.WriteLine($"A leggyengébb átlagot lövő eredményei: {min.Nev} {minAtlag}");
        }
        

        static void Main(string[] args)
        {
            Beolvas();
            KiirLegnagyobbat();
            LegnagyobbOsszes();
            LeggyengebbAtlag();
            Console.ReadKey();
        }
    }
}
