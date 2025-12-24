using System;
using System.Diagnostics;

class BusquedaBinaria
{
    static int BúsquedaBinaria(int[] arreglo, int valorBuscado, out int operaciones)
    {
        int izquierda = 0;
        int derecha = arreglo.Length - 1;
        operaciones = 0;

        while (izquierda <= derecha)
        {
            operaciones++;
            int mitad = (izquierda + derecha) / 2;
            operaciones++;
            
            operaciones++;
            if (arreglo[mitad] == valorBuscado)
            {
                return mitad;
            }

            operaciones++;
            if (arreglo[mitad] < valorBuscado)
            {
                izquierda = mitad + 1;
                operaciones++;
            }
            else
            {
                derecha = mitad - 1;
                operaciones++;
            }
        }
        return -1;
    }

    static void Main()
    {
        Console.Write("Ingrese tamaño del arreglo: ");
        int n = int.Parse(Console.ReadLine());

        int[] arreglo = new int[n];
        for (int i = 0; i < n; i++)
        {
            arreglo[i] = i;
        }

        Console.Write("Valor a buscar: ");
        int valorBuscado = int.Parse(Console.ReadLine());

        Stopwatch sw = Stopwatch.StartNew();
        int indice = BúsquedaBinaria(arreglo, valorBuscado, out int operaciones);
        sw.Stop();

        Console.WriteLine("\nResultado (Indice): " + indice);
        Console.WriteLine("Operaciones elementales (a priori): " + operaciones);
        Console.WriteLine("Tiempo a posteriori (ms): " + sw.Elapsed.TotalMilliseconds);
        Console.WriteLine("Tiempo a posteriori (s): " + sw.Elapsed.TotalSeconds);
        Console.WriteLine("Memoria (bytes): " + (n * sizeof(int) + 16));
    }
}