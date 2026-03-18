using System;
using System.Collections.Generic;

class Produkt
{
    public string Nazwa;
    public decimal Cena;
    public int Ilosc;

    public Produkt(string nazwa, decimal cena, int ilosc)
    {
        Nazwa = nazwa;
        Cena = cena;
        Ilosc = ilosc;
    }

    public override string ToString()
    {
        return $"{Nazwa} | Cena: {Cena} zł | Ilość: {Ilosc}";
    }
}

class Program
{
    static List<Produkt> magazyn = new List<Produkt>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n1 - Wyświetl produkty");
            Console.WriteLine("2 - Dodaj produkt");
            Console.WriteLine("3 - Zwiększ ilość");
            Console.WriteLine("4 - Zmniejsz ilość");
            Console.WriteLine("0 - Wyjście");
            Console.Write("Wybierz: ");

            string wybor = Console.ReadLine();

            switch (wybor)
            {
                case "1":
                    Wyswietl();
                    break;
                case "2":
                    Dodaj();
                    break;
                case "3":
                    Wyswietl();
                    ZmienIlosc(true);
                    break;
                case "4":
                    Wyswietl();
                    ZmienIlosc(false);
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Nieprawidłowy wybór.");
                    break;
            }
        }
    }

    static void Wyswietl()
    {
        if (magazyn.Count == 0)
        {
            Console.WriteLine("Brak produktów.");
            return;
        }

        foreach (var p in magazyn)
            Console.WriteLine(p);
    }

    static void Dodaj()
    {
        Console.Write("Nazwa: ");
        string nazwa = Console.ReadLine();

        Console.Write("Cena: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal cena))
        {
            Console.WriteLine("Błędna cena.");
            return;
        }

        Console.Write("Ilość: ");
        if (!int.TryParse(Console.ReadLine(), out int ilosc))
        {
            Console.WriteLine("Błędna ilość.");
            return;
        }

        magazyn.Add(new Produkt(nazwa, cena, ilosc));
        Console.WriteLine("Dodano produkt.");
    }

    static void ZmienIlosc(bool zwieksz)
    {
        Console.Write("Nazwa produktu: ");
        string nazwa = Console.ReadLine();

        var produkt = magazyn.Find(p => p.Nazwa.Equals(nazwa, StringComparison.OrdinalIgnoreCase));

        if (produkt == null)
        {
            Console.WriteLine("Nie znaleziono produktu.");
            return;
        }

        Console.Write("Ilość: ");
        if (!int.TryParse(Console.ReadLine(), out int zmiana))
        {
            Console.WriteLine("Błędna liczba.");
            return;
        }

        if (zwieksz)
        {
            produkt.Ilosc += zmiana;
            Console.WriteLine("Zwiększono ilość.");
        }
        else
        {
            if (produkt.Ilosc >= zmiana)
            {
                produkt.Ilosc -= zmiana;
                Console.WriteLine("Zmniejszono ilość.");
            }
            else
            {
                Console.WriteLine("Za mało na stanie.");
            }
        }
    }
}
