using System;
using System.Collections.Generic;

public class Product
{
    public string Name { get; set; }
    public decimal Price { get; set; }

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public override string ToString()
    {
        return $"{Name} - {Price:C}";
    }
}

public class ShoppingCart
{
    private List<Product> products;

    public ShoppingCart()
    {
        products = new List<Product>();
    }

    public void AddProduct(Product product)
    {
        products.Add(product);
        Console.WriteLine($"Dodano produkt: {product}");
    }

    public void RemoveProduct(string productName)
    {
        var productToRemove = products.Find(p => p.Name.Equals(productName, StringComparison.OrdinalIgnoreCase));
        if (productToRemove != null)
        {
            products.Remove(productToRemove);
            Console.WriteLine($"Usunięto produkt: {productToRemove}");
        }
        else
        {
            Console.WriteLine($"Produkt '{productName}' nie został znaleziony w koszyku.");
        }
    }

    public void ViewCart()
    {
        if (products.Count == 0)
        {
            Console.WriteLine("Koszyk jest pusty.");
            return;
        }

        Console.WriteLine("Produkty w koszyku:");
        foreach (var product in products)
        {
            Console.WriteLine(product);
        }

        decimal total = 0;
        foreach (var product in products)
        {
            total += product.Price;
        }
        Console.WriteLine($"Łączna cena: {total:C}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        ShoppingCart cart = new ShoppingCart();

        while (true)
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Dodaj produkt");
            Console.WriteLine("2. Usuń produkt");
            Console.WriteLine("3. Pokaż koszyk");
            Console.WriteLine("4. Zakończ");
            Console.Write("Wybierz opcję: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Podaj nazwę produktu: ");
                    string name = Console.ReadLine();
                    break;
                case "2":
                    Console.Write("Podaj nazwę produktu do usunięcia: ");
                    string nameToRemove = Console.ReadLine();
                    cart.RemoveProduct(nameToRemove);
                    break;

                case "3":
                    cart.ViewCart();
                    break;

                case "4":
                    Console.WriteLine("Do zobaczenia!");
                    return;

                default:
                    Console.WriteLine("Nieprawidłowa opcja.");
                    break;
            }
        }
    }
}
