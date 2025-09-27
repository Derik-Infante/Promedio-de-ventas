using System;

namespace MyApp // Note: actual namespace depends on the project name.
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] ventas = new int[7];
            double suma = 0;
            int MayorVenta = 0;


            for (int i = 0; i < ventas.Length; i++)
            {
                Console.WriteLine($"Ingrese la venta del dia {i+1}: ");
                ventas[i] = int.Parse(Console.ReadLine()!);
                suma += ventas[i];
            }

            double promedio = suma / ventas.Length;
            MayorVenta = ventas.Max();

            Console.WriteLine("Total: " + suma);
            Console.WriteLine("Promedio: " + promedio);
            Console.WriteLine("Ventas del mayor dia: " + MayorVenta);
        }
    }
}