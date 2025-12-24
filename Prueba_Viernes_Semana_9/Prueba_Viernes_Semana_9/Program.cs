using System;
using System.Collections.Generic;

public class Prueba
{
    static void Main(string[] args)
    {
        string[] vendedores = new string[3];
        double[,] ventas = new double[3, 3];
        Queue<double> totales = new Queue<double>(); 

        RegistrarDatos(ref ventas, ref vendedores);
        CalcularTotal(ref ventas, ref totales);
        MostrarResumen(ref vendedores, ref totales);
    }

    static void RegistrarDatos(ref double[,] ventas, ref string[] vendedores)
    {
        for(int i = 0; i < 3; i++)
        {
            Console.Write("Escriba el nombre del vendedor: ");
            vendedores[i] = Console.ReadLine().Trim();
            
            for(int j = 0; j < 3; j++)
            {
                Console.Write($"Introduzca la venta #{j+1}: ");
                ventas[i,j] = Convert.ToDouble(Console.ReadLine());
            }
        }
    }

    static void CalcularTotal(ref double[,] ventas, ref Queue<double> totales)
    {
        for(int i = 0; i < 3; i++)
        {
            double sumador = 0.00;
            for(int j = 0; j < 3; j++)
            {
                sumador += ventas[i, j];
            }
            totales.Enqueue(sumador);
        }
    }

    static void MostrarResumen(ref string[] vendedores, ref Queue<double> totales)
    {
        int i = 0;
        Console.WriteLine("Resumen de ventas trimestrales\n");

        foreach (double v in totales)
        {
            Console.WriteLine($"{vendedores[i]} vendio un total de C${v}");
            i++;
        }

        Console.WriteLine($"Total general del trimestre: {totales.Sum()}");

        Console.WriteLine("Contenido de la cola (totales)");
        foreach(double j in totales)
        {
            Console.WriteLine(j);
        }
    }
}