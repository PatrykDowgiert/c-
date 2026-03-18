static void Main()
{
    int choice = int.Parse(Console.ReadLine());
    double variable = double.Parse(Console.ReadLine());

    static double CelsiusToFarenheit(double a)
    {
        return (a * 9 / 5) + 32;
    }
    static double FarenheitToCelsius(double a)
    {
        return (a - 32) * 5 / 9;
    }
    double result = 0;
    switch (choice)
    {
        case 1:
            result = CelsiusToFarenheit(variable);
            break;
        case 2:
            result = FarenheitToCelsius(variable);
            break;
    }
    Console.WriteLine(result);
}
Main();