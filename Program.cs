namespace ConsoleApp7
{
    internal class Program
    {
        static List<Kiadas> kiadasLista = new List<Kiadas>();
        static void Main(string[] args)
        {
            //1. feladat
            try
            {
                string[] sorok = File.ReadAllLines("kiadas.txt");

                foreach (string s in sorok) 
                { 
                    kiadasLista.Add(new Kiadas(s));
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("HIBA! A fájl nem található!");
            }

            //2. feladat
            Console.WriteLine("2.feladat: ");
            Console.WriteLine("Szerő: ");
            string bekertSzerzoNeve = Console.ReadLine();
            int db = kiadasLista.Count(x=> x.Leiras.Contains(bekertSzerzoNeve));
            if (db > 0) 
            {
                Console.WriteLine($"{db}db könyvkiadás");
            }
            else
            {
                Console.WriteLine("Nem adtak ki!");
            }

            //3. feladat
            Console.WriteLine("\n3.feladat:");
            int maxPeldanySzam = kiadasLista.Max(x => x.Peldanyszam);
            int hanyszorFordultElo = kiadasLista.Count(x => x.Peldanyszam == maxPeldanySzam);
            Console.WriteLine($"Legnagyobb példányszám: {maxPeldanySzam}, előfordult {hanyszorFordultElo} alkalommal");

            //4. feladat
            Console.WriteLine("\n4.feladat:");
            var elsoOlyanKulfoldi = kiadasLista.First(x => x.Eredet == "kf" && x.Peldanyszam > 40000);
            if (elsoOlyanKulfoldi != null) 
            {
                Console.WriteLine($"{elsoOlyanKulfoldi.Ev}/{elsoOlyanKulfoldi.Negyedev}. {elsoOlyanKulfoldi.Leiras}");
            }

            //5. feladat
            Console.WriteLine("\n5.feladat:");
            var evekSzerint = kiadasLista.GroupBy(x => x.Ev).OrderBy(y => y.Key);
            List<string> htmlKod = new List<string>();
            Console.WriteLine($"Év\tMagyar kiadás\tMagyar pédányszám\tKülföldi kiadás\tKülföldi példányszám");
            foreach (var csoport in evekSzerint)
            {
                var ma = csoport.Where(x => x.Eredet == "ma");
                var kf = csoport.Where(x => x.Eredet == "kf");

                int magyarDb = ma.Count();
                int magyarOssz = ma.Sum(x => (int)x.Peldanyszam);
                int kulfoldiDb = kf.Count();
                int kulfoldiOssz = kf.Sum(x => (int)x.Peldanyszam);
                Console.WriteLine($"{csoport.Key}\t{magyarDb}\t{magyarOssz}\t{kulfoldiDb}\t{kulfoldiOssz}");

                
            }

        }
    }
}
