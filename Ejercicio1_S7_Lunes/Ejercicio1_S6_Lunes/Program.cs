using System;

public class Ventas_Semanales_Tienda
{
    static void Main(string[] args)
    {
        const int filas = 3;
        const int columnas = 7;
        double[,] ventas = new double[filas, columnas];
        string[] vendedores = new string[filas];
        double[] total_vendedores = new double[filas];
        string[] dias_semana = new string[] { "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado", "Domingo" };
        double venta;

        for (int vendedor = 0; vendedor < filas; vendedor++)
        {
            double totales = 0;
            Console.Write("Escriba el nombre del vendedor: ");
            vendedores[vendedor] = Console.ReadLine();

            for (int dias = 0; dias < columnas; dias++)
            {
                Console.Write($"\nDia {dias_semana[dias]}: ");
                while (!double.TryParse(Console.ReadLine(), out venta))
                {
                    Console.WriteLine("\nDebe introducir un numero real. Intentelo de nuevo\n");
                    Console.Write($"\nDia {dias_semana[dias]}: ");
                }

                ventas[vendedor, dias] = venta;
                totales += venta;
            }
            total_vendedores[vendedor] = totales;
            Console.WriteLine(" ");
        }

        Console.Clear();
        Console.WriteLine("===== Informe =====\n");
        for (int vendedor = 0; vendedor < filas; vendedor++)
        {
            for (int dias = 0; dias < columnas; dias++)
            {
                Console.Write($"{ventas[vendedor, dias]} \t");
            }
            Console.WriteLine();
        }

        Console.WriteLine(" ");
        double mayor = total_vendedores[0];
        for (int vendedor = 0; vendedor < filas; vendedor++)
        {
            Console.WriteLine($"El vendedor {vendedores[vendedor]} vendio C${total_vendedores[vendedor]} durante la semana.");

            if (total_vendedores[vendedor] > mayor)
            {
                mayor = total_vendedores[vendedor];
            }
        }

        for(int j = 0; j < filas; j++)
        {
            if (total_vendedores[j] == mayor)
            {
                Console.WriteLine($"\nEl vendedor {vendedores[j]} fue el mas destacado de la semana.\n");
            }
        }
    }
}