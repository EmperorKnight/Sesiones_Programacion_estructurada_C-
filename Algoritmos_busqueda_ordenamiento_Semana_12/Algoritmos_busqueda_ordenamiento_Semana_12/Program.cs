using System;
using System.Diagnostics;

public class BLineal
{
    static void Main(string[] args)
    {
        int[] datos = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        Console.Write("Ingrese el valor a buscar: ");
        int valorBuscado = Convert.ToInt32(Console.ReadLine());

        int n = datos.Length;

        Console.WriteLine("\nAnalisis a Priori");
        Console.WriteLine($"El orden del polinomio en O^{n} -> Analisis a Priori");
        Console.WriteLine($"Polinomio: 1 + n+1 + n + 1 + 1 = 2n + 4 = n");

        Console.WriteLine("\nAnalisis a Posteriori");
        Stopwatch reloj = new Stopwatch();

        reloj.Start();
        
        int indiceEncontrado = -1;
        for (int i = 0; i < n; i++)
        {
            if (datos[i] == valorBuscado)
            {
                indiceEncontrado = i;
                break;
            }
        }

        reloj.Stop();

        if(indiceEncontrado != -1)
        {
            Console.WriteLine($"El valor {valorBuscado} se encuentra en el indice {indiceEncontrado}.");
        }
        else
        {
            Console.WriteLine($"El valor {valorBuscado} no se encuentra en el arreglo.");
        }

        Console.WriteLine($"El numero de ticks es de {reloj.ElapsedTicks} y el tiempo real del CPU es de ({reloj.Elapsed})");
        Console.WriteLine($"El numero de ticks es de {reloj.ElapsedTicks} y el tiempo real del CPU es de ({reloj.Elapsed.TotalSeconds})");
    }
}