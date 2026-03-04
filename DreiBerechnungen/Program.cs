using System;
using DreiBerechnungen;

Console.ForegroundColor = ConsoleColor.Magenta;


int WahlEingabe;
do
{
    Console.WriteLine("Berechnikeitheit Menü");
    Console.WriteLine("\n 1 für Fakultät \n 2 für Primzahl \n 3 für Fibonacci-Folge\n 4 für Beendenn\n");
    Console.WriteLine("Bitte wählen Sie eine Berechnung aus\n\n\n\n\n");
    WahlEingabe = Convert.ToInt32(Console.ReadLine());


    if (WahlEingabe == 4)
    {
        Console.WriteLine("Ciao, du Hund");
    }
    else
    {
        if (WahlEingabe == 1)
        {
            Berechnungen.Fakultät();
        }
        if (WahlEingabe == 2)
        {
            Berechnungen.Primzahl();
        }
        if (WahlEingabe == 3)
        {
            Berechnungen.Fibinacci();
        }
        Console.ReadKey();
    }
    
    Console.WriteLine("Drücke eine beliebe Taste um ins Hauptmenü zurüchzukehren");
    Console.ReadKey();
    Console.Clear();

} while (WahlEingabe !=4 );




//Console.Clear();
