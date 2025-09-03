//Escribir un programa en el cual se ingresen cuatro numeros, calcular e informar la suma de 
//los dos primeros y el producto del tercero y el cuarto.
using System;

namespace operaciones_aritmeticas
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese el numero 1: ");
            double num1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese el numero 2: ");
            double num2 = double.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese el numero 3: ");
            double num3 = double.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese el numero 4: ");
            double num4 = double.Parse(Console.ReadLine());

            double suma = num1 + num2;
            double producto = num3 * num4;

            Console.WriteLine("==================================================");
            Console.WriteLine($"La suma de los 2 primeros numeros es: ̱{suma}");
            Console.WriteLine("==================================================");
            Console.WriteLine($"El producto del numero 3 y numero 4 es: {producto}");


            Console.ReadKey();
        }
    }
}