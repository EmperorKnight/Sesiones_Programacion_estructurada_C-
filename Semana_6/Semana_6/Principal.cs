using System;
using System.Diagnostics.CodeAnalysis;

public class Arreglos_unidimencional
{
    public static void Main(string[] args)
    {
        int opcion;
        do
        {
            Console.Clear();
            Console.WriteLine("=== Menu principal ===");
            Console.WriteLine("1 = Captura de valores por teclado e impresion");
            Console.WriteLine("2 = Inicializacion de arreglo e impresion");
            Console.WriteLine("3 = Estadisticas de Notas Estudiantes");
            Console.WriteLine("4 = Salir del programa");
            Console.Write("\nIntroduzca su decision: ");
            opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Clear();
                    capturaArreglo();
                    break;
                case 2:
                    Console.Clear();
                    inicalizarArreglo();
                    break;
                case 3:
                    Console.Clear();
                    NotasEstadisticas();
                    break;
                case 4:
                    Console.Clear();
                    Console.WriteLine("==== Salida del programa ===");
                    break;
                default:
                    Console.WriteLine("No disponemos de esta opcion. Intente de nuevo");
                    break;
            }
        } while (opcion != 4);

        Console.Write("Presione cualquier tecla para continuar... ");
        Console.ReadKey();
        Console.Clear();
    }

    static void capturaArreglo()
    {
        int[] valores = new int[3];

        Console.WriteLine("Captura de valore del arreglo: ");
        for (int i = 0; i < valores.Length; i++)
        {
            Console.Write($"Ingrese el valor #{i+1}: ");
            valores[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("\nImpresion de valores del Arreglo: ");
        for (int j = 0; j < valores.Length; j++)
        {
            Console.WriteLine($"Valor {j+1}: {valores[j]}");
        }

        Console.Write("\nPresione ENTER para continuar... ");
        Console.ReadKey();
    }

    static void inicalizarArreglo()
    {
        int[] valores = new int[3] { 1, 2, 3 };

        Console.WriteLine("\nImpresion de valores inicalizados del Arreglo: ");
        for (int j = 0; j < valores.Length; j++)
        {
            Console.WriteLine($"Valor {j+1}: {valores[j]}");
        }

        Console.Write("\nPresione ENTER para continuar... ");
        Console.ReadKey();
    }

    static void NotasEstadisticas()
    {
        int[] notas = new int[3];
        double suma = 0, promedio = 0, nota_maxima, nota_minima;

        Console.WriteLine("Captura de notas del estudiante: ");
        for (int i = 0; i < notas.Length; i++)
        {
            Console.Write($"Ingrese el valor #{i+1}: ");
            notas[i] = Convert.ToInt32(Console.ReadLine());
            suma += notas[i];
        }

        promedio = suma / notas.Length;

        nota_maxima = notas[0];
        nota_minima = notas[0];

        for(int k = 0; k < notas.Length; k++)
        {
            if (notas[k] >= nota_maxima)
            {
                nota_maxima = notas[k];
            }
            else if (notas[k] <= nota_minima)
            {
                nota_minima = notas[k];
            }
        }

        Console.WriteLine("\nImprimir las notas del estudiante: ");
        for (int j = 0; j < notas.Length; j++)
        {
            Console.WriteLine($"Nota #{j+1}: {notas[j]}");
        }

        Console.WriteLine($"\nPromedio del estudiante: {promedio:N2}%");
        Console.WriteLine($"Nota Maxima del estudiante: {nota_maxima:N}");
        Console.WriteLine($"Nota Minima del estudiante: {nota_minima:N}");

        Console.Write("\nPresione ENTER para continuar... ");
        Console.ReadKey();
    }
}