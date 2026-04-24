using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Berek
{
    internal class Program
    {

        public class Forras
        {
            public string Nev, Neme, Munka;
            public int Belepes, Bere;

        }

        static void Main(string[] args)
        {
            StreamReader sr = new StreamReader("berek2020.txt", Encoding.UTF8, false);
            List<Forras> lista = new List<Forras>();
            string fejlec = sr.ReadLine();
            while (!sr.EndOfStream)
            {
                Forras sor = new Forras();
                string[] file = sr.ReadLine().Split(';');
                sor.Nev = file[0];
                sor.Neme = file[1];
                sor.Munka = file[2];
                sor.Belepes = int.Parse(file[3]);
                sor.Bere = int.Parse(file[4]);
                lista.Add(sor);
            }
            sr.Close();

            Console.WriteLine($"3.feladat: Dolgozók száma: {lista.Count} fő");



            Console.WriteLine($"4.feladat: Bérek átlaga: {lista.Average(x => x.Bere)/1000:F1} eFt");



            Console.Write("5.feladat: Kérem egy részleg nevét: ");
            string szoveg =  Console.ReadLine();

            var legnagyobb = lista[0];
            string legnagyobbnakNeve = "";
            bool van = false;

            foreach (var item in lista)
            {
                if (item.Munka == szoveg)
                {
                    if (item.Bere > legnagyobb.Bere)
                    {
                        legnagyobb = item;
                        van = true;
                    }
                }
               
            }

            if (van )
            {
                Console.WriteLine($" \t Neve: {legnagyobb.Nev} \n\t Neme: {legnagyobb.Neme} \n\t Belépés: {legnagyobb.Belepes} \n\t Bér: {legnagyobb.Bere} Forint");
            }
            else
            {
                Console.WriteLine("A megadott részleg nem létezik a cégnél!");
            }



            Console.WriteLine($"7.feladat: Statisztika \t");
            Dictionary<string, int> adatok = new Dictionary<string, int>();
            foreach (var item in lista)
            {
                if (adatok.ContainsKey(item.Munka))
                {
                    adatok[item.Munka]++;
                }
                else
                {
                    adatok[item.Munka] = 1;
                }
            }
            foreach (var item in adatok)
            {
                Console.WriteLine($"\t{item.Key} - {item.Value} fő");
            }


            Console.ReadKey();

        }
    }
}
