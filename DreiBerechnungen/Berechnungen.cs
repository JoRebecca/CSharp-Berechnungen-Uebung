using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DreiBerechnungen
{
    public class Berechnungen
    {
        public static void Fakultät()
        {
            Console.WriteLine("Bitte geben Sie eine Zahl ein");
            int zahl = Convert.ToInt32(Console.ReadLine());
            int ergebnis = 0;

            if (zahl == 0 || zahl == 1)
            {
                Console.WriteLine("Alter dafür brauchst du doch kein fucking Programm");
            }
            else
            {
                for (int i = 0; i < zahl; i++)
                {
                    ergebnis = zahl * i;
                }
                Console.WriteLine($"Das Ergebnis ist {ergebnis}");
            }
        }

        public static bool Primzahl()
        {
            Console.WriteLine("Bitte geben Sie eine Zahl zur Überprüfung ein");
            int zahl = Convert.ToInt32(Console.ReadLine());
            bool ergebnis = true;

            for (var i = 2; i <= Math.Sqrt(zahl); i++)
            {
                if (zahl % i == 0)
                {
                    ergebnis = false;
                    break;
                }
            }

            if (ergebnis == true)
            { Console.WriteLine($"{zahl} ist eine Primzahl"); }
            else
            { Console.WriteLine($"{zahl} ist keine Primzahl"); }
            return true;
        }

        public static void Fibinacci()
        {
            Console.WriteLine("Bitte geben Sie ein wie viele Fibonacci Zahlen ausgegeben werden sollten: ");
            int anzahlDauer = Convert.ToInt32(Console.ReadLine());
            int a = 0;
            int b = 1;

            for (int i = 0; i < anzahlDauer; i++)
            {
                Console.Write(a + ", ");
                int neueZahl = a + b;
                a = b;
                b = neueZahl;
            }
        }


       
    }
}
