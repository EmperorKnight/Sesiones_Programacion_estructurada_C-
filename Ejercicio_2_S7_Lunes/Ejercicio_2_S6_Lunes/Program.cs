using System;

public class Ventas_Semanales_Tienda
{
    static void Main(string[] args)
    {
        const int filas = 4;
        const int columnas = 3;
        double[,] calificaciones = new double[filas, columnas];
        string[] estudiantes = new string[filas];
        double[] promedios = new double[filas];
        double nota;

        for (int estudiante = 0; estudiante < filas; estudiante++)
        {
            double total = 0;
            Console.Write("Escriba el nombre del estudiante: ");
            estudiantes[estudiante] = Console.ReadLine();

            for (int calificacion = 0; calificacion < columnas; calificacion++)
            {
                Console.Write($"Nota #{calificacion+1}: ");
                while (!double.TryParse(Console.ReadLine(), out nota))
                {
                    Console.WriteLine("\nDebe introducir un numero real. Intentelo de nuevo\n");
                    Console.Write($"\nEstudiante #{calificacion+1}: ");
                }

                calificaciones[estudiante, calificacion] = nota;
                total += nota;
            }
            promedios[estudiante] = total / columnas;
            Console.WriteLine(" ");
        }

        Console.Clear();
        Console.WriteLine("===== Notas de los estudiantes =====\n");
        for (int estudiante = 0; estudiante < filas; estudiante++)
        {
            for (int calificacion = 0; calificacion < columnas; calificacion++)
            {
                Console.Write($"{calificaciones[estudiante, calificacion]} \t");
            }
            Console.WriteLine();
        }

        Console.WriteLine(" ");
        double mayor = promedios[0];
        for (int estudiante = 0; estudiante < filas; estudiante++)
        {
            Console.WriteLine($"El promedio del estudiante {estudiantes[estudiante]} es del {promedios[estudiante]}%");

            if (promedios[estudiante] > mayor)
            {
                mayor = promedios[estudiante];
            }
        }

        Console.WriteLine($"\nEl promedio general del grupo es del {promedios.Sum() / filas}%");

        for (int j = 0; j < filas; j++)
        {
            if (promedios[j] == mayor)
            {
                Console.WriteLine($"\nEl estudiante {estudiantes[j]} fue el mas destacado.\n");
            }
        }
    }
}