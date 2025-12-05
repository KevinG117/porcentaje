using System;

class Program
{
    static void Main(string[] args)
    {

        Console.Write("Ingrese el primer número: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el segundo número: ");
        int b = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el tercer número: ");
        int c = int.Parse(Console.ReadLine());

        Console.Write("Ingrese el cuarto número: ");
        int d = int.Parse(Console.ReadLine());


        int suma = a + b + c + d;
        int resta = a - b - c - d;
        int multiplicacion = a * b * c * d;
        int modulo = a % b;


        Console.WriteLine("\nRESULTADOS:");
        Console.WriteLine("Suma: " + suma);
        Console.WriteLine("Resta: " + resta);
        Console.WriteLine("Multiplicación: " + multiplicacion);
        Console.WriteLine("Módulo (a % b): " + modulo);

        Console.WriteLine("\nPresione una tecla para salir...");
        Console.ReadKey();
    }
}