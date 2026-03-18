using System;
using System.Collections.Generic;

class MojaGaleria
{
    private List<string> zdjecia;

    public MojaGaleria()
    {
        zdjecia = new List<string>();
    }

    public void DodajZdjecie(string nazwa)
    {
        if (!zdjecia.Contains(nazwa))
        {
            zdjecia.Add(nazwa);
            Console.WriteLine($"Dodano: {nazwa}");
        }
        else
        {
            Console.WriteLine("To zdjęcie już istnieje");
        }
    }

    public void UsunZdjecie(string nazwa)
    {
        if (zdjecia.Contains(nazwa))
        {
            zdjecia.Remove(nazwa);
            Console.WriteLine($"Usunięto: {nazwa}");
        }
        else
        {
            Console.WriteLine("Nie znaleziono takiego zdjęcia");
        }
    }

    public void PokazZdjecia()
    {
        if (zdjecia.Count == 0)
        {
            Console.WriteLine("Galeria jest pusta");
        }
        else
        {
            Console.WriteLine("Zdjęcia w galerii:");
            foreach (string zdjecie in zdjecia)
            {
                Console.WriteLine(zdjecie);
            }
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        MojaGaleria galeria = new MojaGaleria();
        string wybor;

        do
        {
            Console.WriteLine("\nMENU");
            Console.WriteLine("1. Dodaj zdjęcie");
            Console.WriteLine("2. Usuń zdjęcie");
            Console.WriteLine("3. Pokaż zdjęcia");
            Console.WriteLine("4. Zakończ");
            Console.Write("Wybierz opcję: ");
            wybor = Console.ReadLine();

            switch (wybor)
            {
                case "1":
                    Console.Write("Podaj nazwę zdjęcia do dodania: ");
                    string dodaj = Console.ReadLine();
                    galeria.DodajZdjecie(dodaj);
                    break;

                case "2":
                    Console.Write("Podaj nazwę zdjęcia do usunięcia: ");
                    string usun = Console.ReadLine();
                    galeria.UsunZdjecie(usun);
                    break;

                case "3":
                    galeria.PokazZdjecia();
                    break;

                case "4":
                    break;
            }

        } while (wybor != "4");
    }
}
