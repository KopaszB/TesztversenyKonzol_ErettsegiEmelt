using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace TesztversenyKonzol
{
    internal class Program
    {
        static List<Teszt> tesztek = new List<Teszt>();
        static Teszt versenyzo;
        static string megoldas;
        static int[] pont = new int[] { 3, 3, 3, 3, 3, 4, 4, 4, 4, 4, 5, 5, 5, 6 };
        static void Main(string[] args)
        {
            Beolvas();
            // Kiir();
            Feladat1();
            Feladat2();
            Feladat3();
            Feladat4();
            Feladat5();
            Feladat6();
            Feladat7();



            Console.ReadKey();  
        }

        private static void Feladat7()
        {
            var legnagyobbHarom = tesztek.Select(x => x.Pontszam).Distinct().OrderByDescending(x => x).Take(3).ToList();
            Console.WriteLine("\n7. feladat: A verseny legjobbjai:");
            tesztek = tesztek.OrderByDescending(x => x.Pontszam).ThenBy(x => x.VersenyzoKod).ToList();
            int i = 1;
            foreach (var item in tesztek)
            {
                if (legnagyobbHarom.Contains(item.Pontszam))
                {
                    Console.WriteLine($"{i}. díj ({item.Pontszam}): {item.VersenyzoKod} ");
                    i++;
                }
            }
            
        }

        private static void Feladat6()
        {
            using (StreamWriter ir = new StreamWriter("pontok.txt"))
            {
                foreach (var item in tesztek)
                {
                    int pontszam = 0;
                    for (int i = 0; i < 14; i++)
                    {
                        if (item.Valasz[i] == megoldas[i])
                        {
                            pontszam += pont[i];
                        }
                    }
                    item.Pontszam = pontszam;
                    ir.WriteLine($"{item.VersenyzoKod} {item.Pontszam}");
                }
            }

        }

        private static void Feladat5()
        {
            Console.Write("\n5. feladat: A feladat sorszáma = ");
            int sorszam = int.Parse(Console.ReadLine());  
            int helyes = tesztek.Count(x => x.Valasz[sorszam - 1] == megoldas[sorszam - 1]);  
            int osszes = tesztek.Count;
            Console.WriteLine($"A feladatra {helyes} fő, a versenyzők {(double)helyes*100/osszes:f2}%-a adott helyes\nválaszt.");
        }

        private static void Feladat4()
        {
            Console.WriteLine("\n4. feladat:");
            Console.WriteLine(megoldas+"\t(a helyes megoldás)");
            for (int i = 0; i < 14; i++)
            {
                if (megoldas[i] == versenyzo.Valasz[i])
                {
                    Console.Write("+");
                }
                else
                {
                    Console.Write(" ");
                }
            }
            /*
             string eredmeny = new string(
                megoldas.Zip(versenyzo.Valasz, (m, v) => m == v ? '+' : ' ').ToArray()
             );
             */
            Console.WriteLine("(a versenyző helyes válaszai)");
        }

        private static void Feladat3()
        {
            Console.Write("\n3. feladat: A versenyző azonosítója = ");
            string azonosito = Console.ReadLine();
            versenyzo = tesztek.FirstOrDefault(x => x.VersenyzoKod.ToLower() == azonosito.ToLower());
            Console.WriteLine($"{versenyzo.Valasz}\t(a versenyző válasza)");
        }

        private static void Feladat2()
        {
            Console.WriteLine($"\n2. feladat: A vetélkedőn {tesztek.Count} versenyző indult.");
        }

        private static void Feladat1()
        {
            Console.WriteLine("1. feladat: Az adatok beolvasása ");
        }

        private static void Kiir()
        {
            foreach (var item in tesztek)
            {
                Console.WriteLine($"{item.VersenyzoKod,-6}{item.Valasz}");
            }
        }

        static void Beolvas()
        {
            using (StreamReader olvas = new StreamReader("valaszok.txt"))
            {
                megoldas = olvas.ReadLine();
                while (!olvas.EndOfStream)
                {
                    string[] sor = olvas.ReadLine().Split(' ');
                    int pszam = 0;
                    tesztek.Add(new Teszt(sor[0], sor[1], pszam));
                }
            }
        }
    }
}
