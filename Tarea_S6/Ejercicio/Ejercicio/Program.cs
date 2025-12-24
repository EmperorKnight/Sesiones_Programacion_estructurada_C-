using System;
using System.Collections.Generic;

public class GestionClinicaEdades
{
    static int[] ages = new int[20];

    static void Main(string[] args)
    {
        int i = 0;
        Console.Clear();
        Console.WriteLine("=== Bienvenido a la clinica 'La Fulana' ===");
        Console.WriteLine("Introduzca las edades de 20 pacientes\n");

        do
        {
            try
            {
                Console.Write($"Paciente #{i+1}: ");
                ages[i] = Convert.ToInt32(Console.ReadLine());
                i++;
            }
            catch (FormatException)
            {
                Console.WriteLine("Debe introducir un numero entero. Intentelo de nuevo\n");
            }
        } while (i != 20);

        List<int> kids = new List<int>();
        List<int> youths = new List<int>();
        List<int> adults = new List<int>();
        List<int> olders = new List<int>();

        Console.Clear();
        gruposDeEdades(ref kids, ref youths, ref adults, ref olders);
        mostrar(ref kids, ref youths, ref adults, ref olders);

        Console.Write("\nPresione ENTER para salir del programa.... ");
        Console.ReadKey();
        Console.Clear();
    }

    static void gruposDeEdades(ref List<int> kids, ref List<int> youths, ref List<int> adults, ref List<int> olders)
    {
        foreach(int k in ages)
        {
            if (k >= 0 && k <= 12)
            {
                kids.Add(k);
            }
            else if (k >= 13 && k <= 25)
            {
                youths.Add(k);
            }
            else if (k >= 26 && k <= 60)
            {
                adults.Add(k);
            }
            else if(k > 60)
            {
                olders.Add(k);
            }
        } 
    }

    static void mostrar(ref List<int> kids, ref List<int> youths, ref List<int> adults, ref List<int> olders)
    {
        if (kids.Count == 0 && youths.Count == 0 && adults.Count == 0 && olders.Count == 0)
        {
            Console.WriteLine("\nNo hay ningun paciente en la clinica");
        }
        else
        {
            double promedio_ages = ages.Sum() / ages.Length;
            Console.WriteLine($"\nEdad promedio de los pacientes {promedio_ages:N1}");
        }

        if (kids.Count == 0)
        {
            Console.WriteLine("\n=== No hay ningun paciente niño en la clinica ===");
        }
        else
        {
            double promedio_kids = kids.Sum() / kids.Count;
            Console.WriteLine($"\nHay un total de {kids.Count} niños en la clinica");
            Console.WriteLine($"Edad promedio de los niños {promedio_kids:N1}");
        }

        if (youths.Count == 0)
        {
            Console.WriteLine("\n=== No hay ningun paciente adolescentes en la clinica ===");
        }
        else
        {
            double promedio_youths = youths.Sum() / youths.Count;
            Console.WriteLine($"\nHay un total de {youths.Count} adolescentes en la clinica");
            Console.WriteLine($"Edad promedio de los adolescentes {promedio_youths:N1}");
        }

        if (adults.Count == 0)
        {
            Console.WriteLine("\n=== No hay ningun paciente adulto en la clinica ===");
        }
        else
        {
            double promedio_adults = adults.Sum() / adults.Count;
            Console.WriteLine($"\nHay un total de {adults.Count} adultos en la clinica");
            Console.WriteLine($"Edad promedio de los adultos {promedio_adults:N1}");
        }

        if (olders.Count == 0)
        {
            Console.WriteLine("\n=== No hay ningun paciente anciano en la clinica ===");
        }
        else
        {
            double promedio_olders = olders.Sum() / olders.Count;

            if (olders.Count >= 5)
            {
                Console.WriteLine("\n==== Alerta de riesgo ====");
                Console.WriteLine($"Hay un total de {olders.Count} ancianos en la clinica");
                Console.WriteLine($"Edad promedio de los ancianos {promedio_olders:N1}");
            }
            else
            {
                Console.WriteLine($"\nHay un total de {olders.Count} ancianos en la clinica");
                Console.WriteLine($"Edad promedio de los ancianos {promedio_olders:N1}");
            }
        }
    }
}