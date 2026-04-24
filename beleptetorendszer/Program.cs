using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace BeleptetoRendszer
{
    class Esemeny
    {
        public string TanuloId { get; set; }
        public string Ido { get; set; }
        public int Kod { get; set; }
        public int OsszPerc { get; set; }

        public Esemeny(string sor)
        {
            string[] adatok = sor.Split(' ');
            TanuloId = adatok[0];
            Ido = adatok[1];
            Kod = int.Parse(adatok[2]);

            string[] idoReszek = Ido.Split(':');
            OsszPerc = int.Parse(idoReszek[0]) * 60 + int.Parse(idoReszek[1]);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            List<Esemeny> esemenyek = new List<Esemeny>();

            if (!File.Exists("bedat.txt"))
            {
                Console.WriteLine("Hiba: A bedat.txt hiányzik!");
                Console.ReadKey();
                return;
            }

            foreach (string sor in File.ReadAllLines("bedat.txt"))
            {
                if (!string.IsNullOrWhiteSpace(sor))
                    esemenyek.Add(new Esemeny(sor));
            }

            Console.WriteLine("2. feladat");
            var elso = esemenyek.FirstOrDefault(e => e.Kod == 1);
            var utolso = esemenyek.LastOrDefault(e => e.Kod == 2);
            Console.WriteLine($"Az első tanuló {elso?.Ido}-kor lépett be a főkapun.");
            Console.WriteLine($"Az utolsó tanuló {utolso?.Ido}-kor lépett ki a főkapun.");

            using (StreamWriter sw = new StreamWriter("kesok.txt"))
            {
                int start = 7 * 60 + 51;
                int veg = 8 * 60 + 15;
                foreach (var e in esemenyek)
                {
                    if (e.Kod == 1 && e.OsszPerc >= start && e.OsszPerc <= veg)
                        sw.WriteLine($"{e.Ido} {e.TanuloId}");
                }
            }

            Console.WriteLine("4. feladat");
            int ebedelok = esemenyek.Count(e => e.Kod == 3);
            Console.WriteLine($"A menzán aznap {ebedelok} tanuló ebédelt.");

            Console.WriteLine("5. feladat");
            int konyvtarasok = esemenyek.Where(e => e.Kod == 4).Select(e => e.TanuloId).Distinct().Count();
            Console.WriteLine($"Aznap {konyvtarasok} tanuló kölcsönzött a könyvtárban.");
            Console.WriteLine(konyvtarasok > ebedelok ? "Többen voltak, mint a menzán." : "Nem voltak többen, mint a menzán.");

            Console.WriteLine("6. feladat");
            Console.WriteLine("Az érintett tanulók:");
            List<string> erintettek = new List<string>();
            var szunetBelepok = esemenyek.Where(e => e.Kod == 1 && e.OsszPerc >= 10 * 60 + 50 && e.OsszPerc <= 11 * 60);

            foreach (var e in szunetBelepok)
            {
                bool voltBent = esemenyek.Any(x => x.TanuloId == e.TanuloId && x.OsszPerc < 10 * 60 + 45);
                bool kilepettSzabalyosan = esemenyek.Any(x => x.TanuloId == e.TanuloId && x.Kod == 2 && x.OsszPerc >= 10 * 60 + 45 && x.OsszPerc < e.OsszPerc);
                if (voltBent && !kilepettSzabalyosan) erintettek.Add(e.TanuloId);
            }
            Console.WriteLine(string.Join(" ", erintettek));

            Console.WriteLine("7. feladat");
            Console.Write("Egy tanuló azonosítója=");
            string keresett = Console.ReadLine()?.ToUpper();

            var mozgások = esemenyek.Where(e => e.TanuloId == keresett && (e.Kod == 1 || e.Kod == 2)).ToList();

            if (mozgások.Count == 0)
            {
                Console.WriteLine("Ilyen azonosítójú tanuló aznap nem volt az iskolában.");
            }
            else
            {
                var elsoBe = mozgások.FirstOrDefault(e => e.Kod == 1);
                var utolsoKi = mozgások.LastOrDefault(e => e.Kod == 2);

                if (elsoBe != null && utolsoKi != null)
                {
                    int kulonbseg = utolsoKi.OsszPerc - elsoBe.OsszPerc;
                    Console.WriteLine($"A tanuló érkezése és távozása között {kulonbseg / 60} óra {kulonbseg % 60} perc telt el.");
                }
                else
                {
                    Console.WriteLine("Hiányzó belépési vagy kilépési adat.");
                }
            }

            Console.ReadKey();
        }
    }
}