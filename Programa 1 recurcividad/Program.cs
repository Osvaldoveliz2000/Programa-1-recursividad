using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese un número: ");
        int n = int.Parse(Console.ReadLine());

        int resultado = Factorial(n);

        Console.WriteLine("El factorial es: " + resultado);
        Console.ReadKey();
    }

    static int Factorial(int n)
    {
        if (n == 0)
            return 1;

        return n * Factorial(n - 1);
    }
}
