using System;

public struct Estudiante
{
    public string nombre;
    public int edad;
    public double nota;
}

namespace Arreglo_Estructura
{
    internal class Registro_Estudiante
    {
        static void Main(string[] args)
        {
            int edad1;
            string nombre1;
            double nota1;
            Console.Clear();
            int cantidad;
            Console.Write("Introduzca la cantidad de estudiante a registrar: ");
            cantidad = Convert.ToInt32(Console.ReadLine());

            Estudiante[] estudiantes = new Estudiante[cantidad];

            Console.WriteLine("\n===== Captura de datos =====");
            for (int i = 0; i < cantidad; i++)
            {
                Console.Write($"\nNombre del estudiante #{i + 1}: ");
                nombre1 = Console.ReadLine();
                
                Console.Write("Edad del estudiante: ");
                while (!int.TryParse(Console.ReadLine(), out edad1))
                {
                    Console.WriteLine("Debe introducir un numero entero. Intetelo de nuevo\n");
                    Console.Write($"Edad del estudiante: ");
                }

                Console.Write("Introduzca la nota del estudiante: ");
                while (!double.TryParse(Console.ReadLine(), out nota1))
                {
                    Console.WriteLine("Debe introducir un numero real. Intetelo de nuevo\n");
                    Console.Write("Introduzca la nota del estudiante: ");
                }

                if(edad1 < 18)
                {
                    Console.WriteLine("Es menor de edad, no es posible el registro");
                    estudiantes[i].nombre = null;
                }
                else if(edad1 >= 40)
                {
                    Console.WriteLine("Es my mayor, no es posible el registro");
                    estudiantes[i].nombre = null;
                }
                else
                {
                    estudiantes[i].nombre = nombre1;
                    estudiantes[i].edad = edad1;
                    estudiantes[i].nota = nota1;
                }
            }

            Console.Clear();
            Console.WriteLine("====== Salida de datos ======");
            for (int i = 0; i < cantidad; i++)
            {
                if (estudiantes[i].nombre != null)
                {
                    Console.WriteLine($"\nNombre: {estudiantes[i].nombre}");
                    Console.WriteLine($"Edad: {estudiantes[i].edad}");
                    Console.WriteLine($"Nota: {estudiantes[i].nota:N2}");
                }
            }
            Console.ReadKey();

            Console.Clear();
            Console.Write("Escriba el nombre del estudiante a modificar: ");
            string nombreT = Console.ReadLine().ToLower();
            for (int i = 0; i < cantidad; i++)
            {
                if (estudiantes[i].nombre != null && estudiantes[i].nombre.ToLower() == nombreT)
                {
                    Console.Write("\nEscriba el nuevo nombre: ");
                    string nombre2 = Console.ReadLine();
                    estudiantes[i].nombre = nombre2;
                }
            }

            Console.Clear();
            Console.WriteLine("====== Salida de datos ======");
            for (int i = 0; i < cantidad; i++)
            {
                if (estudiantes[i].nombre != null)
                {
                    Console.WriteLine($"\nNombre: {estudiantes[i].nombre}");
                    Console.WriteLine($"Edad: {estudiantes[i].edad}");
                    Console.WriteLine($"Nota: {estudiantes[i].nota:N2}");
                }  
            }
            Console.ReadKey();

            Console.Clear();
            Console.Write("Escriba el nombre del estudiante a borrar: ");
            string nombreBuscar = Console.ReadLine().ToLower();
            for (int i = 0; i < cantidad; i++)
            {
                if (estudiantes[i].nombre != null && estudiantes[i].nombre.ToLower() == nombreBuscar)
                {
                    if(i == cantidad-1)
                    {
                        estudiantes[i].nombre = null;
                        estudiantes[i].edad = 0;
                        estudiantes[i].nota = 0.0;
                    }
                    else
                    {
                        estudiantes[i] = estudiantes[i+1];
                        estudiantes[i+1].nombre = null;
                        estudiantes[i+1].edad = 0;
                        estudiantes[i+1].nota = 0.0;
                    }   
                }
            }
            Console.WriteLine("\nEstudiante borrado con exito");
            Console.ReadKey();

            Console.Clear();
            Console.Write("===== Salida de datos =====");
            for (int i = 0; i < cantidad; i++)
            {
                if (estudiantes[i].nombre != null)
                {
                    Console.WriteLine($"\nNombre: {estudiantes[i].nombre}");
                    Console.WriteLine($"Edad: {estudiantes[i].edad}");
                    Console.WriteLine($"Nota: {estudiantes[i].nota:N2}");
                }
            }
        }
    }
}