using System;

public class Case2
{
    static void Main(string[] args)
    {
        int[] semana1 = new int[7];
        int[] semana2 = new int[7];
        int[] total = new int[7];
        string[] dias_semana = new string[] { "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado", "Domingo" };

        Console.WriteLine("Introduzca los viajes de la semana 1\n");
        int l = 0;
        while (l < semana1.Length)
        {
            Console.Write($"Dia {dias_semana[l]}: ");
            if (!int.TryParse(Console.ReadLine(), out int viaje))
            {
                Console.WriteLine("\nDebe introducir un numero entero. Intentelo de nuevo\n");
            }
            else
            {
                semana1[l] = viaje;
                l++;
            }
        }

        Console.WriteLine("\nIntroduzca los viajes de la semana 2\n");
        int j = 0;
        while (j < semana2.Length)
        {
            Console.Write($"Dia {dias_semana[j]}: ");
            if (!int.TryParse(Console.ReadLine(), out int viaje))
            {
                Console.WriteLine("\nDebe introducir un numero entero. Intentelo de nuevo\n");
            }
            else
            {
                semana2[j] = viaje;
                j++;
            }
        }

        for (int i = 0; i < total.Length; i++)
        {
            total[i] = semana1[i] + semana2[i];
        }

        Console.Clear();
        Console.WriteLine("Viajes de cada semana y total general");

        Console.WriteLine("\nSemana 1");
        for (int i = 0; i < semana1.Length; i++)
        {
            Console.Write($"Dia {dias_semana[i]}: ");
            Console.Write(semana1[i]);
            Console.WriteLine(" ");
        }

        Console.WriteLine("\nSemana 2");
        for (int i = 0; i < semana2.Length; i++)
        {
            Console.Write($"Dia {dias_semana[i]}: ");
            Console.Write(semana2[i]);
            Console.WriteLine(" ");
        }

        Console.WriteLine("\nTotal general");
        for (int i = 0; i < total.Length; i++)
        {
            Console.Write($"Dia {dias_semana[i]}: ");
            Console.Write(total[i]);
            Console.WriteLine(" ");
        }

        Console.Write("\nPresione ENTER para salir del programa... ");
        Console.ReadKey();
        Console.Clear();
    }
}