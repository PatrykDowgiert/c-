static void Main()
{
    int choice = int.Parse(Console.ReadLine());
    double number1 = double.Parse(Console.ReadLine());
    double number2 = double.Parse(Console.ReadLine());

    double result = 0;
    static double Add(double a, double b)
    {
        return a + b;
    }
    static double Less(double a, double b)
    {
        return a - b;
    }
    static double Multiply(double a, double b)
    {
        return a * b;
    }
    static double Divide(double a, double b)
    {
        return a / b;
    }
    switch (choice)
    {
        case 1:
            result = Add(number1, number2);
            break;
        case 2:
            result = Less(number1, number2);
            break;
        case 3:
            result = Multiply(number1, number2);
            break;
        case 4:
            result = Divide(number1, number2);
            break;
    }
    Console.WriteLine(result);
}
Main();