using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Dolgozok
{
    class Dolgozo
    {
        public string Vezeteknev { get; set; }
        public string Keresztnev { get; set; }
        public string Nem { get; set; }
        public int Eletkor { get; set; }
        public int Fizetes { get; set; }

        public Dolgozo(string sor)
        {
            string[] adatok = sor.Split(' ');
            Vezeteknev = adatok[0];
            Keresztnev = adatok[1];
            Nem = adatok[2];
            Eletkor = int.Parse(adatok[3]);
            Fizetes = int.Parse(adatok[4]);
        }

        public override string ToString()
        {
            return $"{Vezeteknev} {Keresztnev} {Nem} {Eletkor} {Fizetes} Ft";
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Dolgozo> dolgozok = new List<Dolgozo>();

            // 2
            try
            {
                foreach (string sor in File.ReadAllLines("adatok.txt"))
                {
                    dolgozok.Add(new Dolgozo(sor));
                }
            }
            catch
            {
                Console.WriteLine("Hiba a fájl beolvasásakor!");
                return;
            }

            // 3
            Console.WriteLine($"3. feladat: Dolgozók száma: {dolgozok.Count} fő");

            // 4
            int osszeg = dolgozok
                .Where(d => d.Eletkor < 25)
                .Sum(d => d.Fizetes);

            Console.WriteLine($"4. feladat: 25 év alattiak összfizetése: {osszeg} Ft");

            // 5
            Dolgozo maxFizetesu = dolgozok
                .OrderByDescending(d => d.Fizetes)
                .First();

            Console.WriteLine("5. feladat: Legnagyobb fizetésű dolgozó:");
            Console.WriteLine(maxFizetesu);

            // 6
            Console.Write("6. feladat: Adjon meg egy összeget: ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int osszegInput))
            {
                Console.WriteLine("Nem számot adott meg.");
            }
            else
            {
                bool van = dolgozok.Any(d => d.Fizetes > osszegInput);

                if (van)
                    Console.WriteLine("Van ilyen dolgozó.");
                else
                    Console.WriteLine("Nincs ilyen dolgozó.");
            }

            // 7
            var kiskoruak = dolgozok.Where(d => d.Eletkor < 18);

            using (StreamWriter sw = new StreamWriter("diakok.txt"))
            {
                foreach (var d in kiskoruak)
                {
                    sw.WriteLine($"{d.Vezeteknev} {d.Keresztnev} {d.Nem} {d.Eletkor} {d.Fizetes}");
                }
            }

            Console.WriteLine("A kiskorú dolgozók kiírása megtörtént (diakok.txt).");
        }
    }
}
