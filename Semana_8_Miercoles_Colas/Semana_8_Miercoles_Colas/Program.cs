using System;
using System.Collections.Generic;

public class Colas
{
    static void Limpiar()
    {
        Console.Clear();
    }

    static void Main(string[] args)
    {
        int opcion;
        int turno = 0;
        Queue<string> cola = new Queue<string>();
        Limpiar();
        do
        {
            Console.WriteLine("**** Sucursal bancaria ****");
            Console.WriteLine("1 = Registrar estudiante");
            Console.WriteLine("2 = Atender estudiante");
            Console.WriteLine("3 = Mostrar proximo estudiante");
            Console.WriteLine("4 = Mostrar cantidad de estudiantes en espera");
            Console.WriteLine("5 = Mostrar todos los estudiantes en espera");
            Console.WriteLine("6 = Eliminar todo el registro");
            Console.WriteLine("7 = Buscar estudiante por nombre");
            Console.WriteLine("8 = Salir del programa");
            Console.Write("\nIntroduzca su decision: ");
            while (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Debe introducir un numero entero. Intentelo de nuevo");
                Console.Write("\nIntroduzca su decision: ");
            }

            if (opcion == 1)
            {
                while (true)
                {
                    Console.WriteLine($"\nTurno #{turno+1}");
                    Console.Write("Escriba su nombre: ");
                    string nombre = Console.ReadLine()?.Trim();

                    if (string.IsNullOrEmpty(nombre) || string.IsNullOrWhiteSpace(nombre))
                    {
                        Console.WriteLine("No debe dejar en blanco un campo. Intentelo de nuevo");
                        continue;
                    }

                    Console.Write("Escriba su carrera: ");
                    string carrera = Console.ReadLine()?.Trim();

                    if (string.IsNullOrEmpty(carrera) || string.IsNullOrWhiteSpace(carrera))
                    {
                        Console.WriteLine("No debe dejar en blanco un campo. Intentelo de nuevo");
                        continue;
                    }

                    Console.Write("Escriba el tramite a realizar: ");
                    string tramite = Console.ReadLine()?.Trim();

                    if (string.IsNullOrEmpty(tramite) || string.IsNullOrWhiteSpace(tramite))
                    {
                        Console.WriteLine("No debe dejar en blanco un campo. Intentelo de nuevo");
                        continue;
                    }

                    string registro = $"{nombre} - {carrera} - {tramite} - Turno #{turno+1}";
                    cola.Enqueue(registro);
                    Console.WriteLine("Estudiante registrado con exito\n");
                    turno+=1;
                    break;
                }
            }

            else if (opcion == 2)
            {
                if (cola.Count > 0)
                {
                    string atendido = cola.Dequeue();
                    Console.WriteLine($"El estudiante {atendido} ha sido atendido");
                }
                else
                {
                    Console.WriteLine("No hay estudiantes por atender\n");
                }
            }

            else if (opcion == 3)
            {
                if (cola.Count > 0)
                {
                    string proximo = cola.Peek();
                    Console.WriteLine($"El proximo estudiante a atender es {proximo}");
                    ;
                }
                else
                {
                    Console.WriteLine("No hay estudiantes por atender\n");
                }
            }

            else if (opcion == 4)
            {
                if (cola.Count > 0)
                {
                    int cantidad = cola.Count;
                    Console.WriteLine($"La cantidad de estudiantes a atender son {cantidad}");
                }
                else
                {
                    Console.WriteLine("No hay estudiantes por atender\n");
                }
            }

            else if (opcion == 5)
            {
                int j = 0;
                if (cola.Count > 0)
                {
                    Console.WriteLine("\n**** Estudiantes a atender ****");
                    foreach (var i in cola)
                    {
                        j++;
                        Console.WriteLine($"Estudiante #{j}: {i}");
                    }
                }
                else
                {
                    Console.WriteLine("No hay estudiantes para mostrar\n");
                }
            }

            else if (opcion == 6)
            {
                if (cola.Count > 0)
                {
                    cola.Clear();
                    Console.WriteLine("Todo el registro eliminado con exito\n");
                }
                else
                {
                    Console.WriteLine("No hay registros por eliminar\n");
                }
            }

            else if(opcion == 7)
            {
                if (cola.Count > 0)
                {
                    while (true)
                    {
                        Console.Write("\nEscriba el nombre del estudiante a buscar: ");
                        string nombreBuscar = Console.ReadLine().Trim().ToLower();
                        if (string.IsNullOrWhiteSpace(nombreBuscar) || string.IsNullOrEmpty(nombreBuscar))
                        {
                            Console.WriteLine("No es posible buscar a alguien si no escribe su nombre. Intentelo de nuevo\n");
                        }
                        else
                        {
                            bool encontrado = false;
                            foreach (var estudiante in cola)
                            {
                                if (estudiante.ToLower().Contains(nombreBuscar))
                                {
                                    Console.WriteLine("Estudiante encontrado: ");
                                    Console.WriteLine(estudiante + "\n");
                                    encontrado = true;
                                }
                            }

                            if (encontrado == false)
                            {
                                Console.WriteLine("Estudiante no encontrado");
                            }
                        }
                        break;
                    }
                }
                else
                {
                    Console.WriteLine("No hay registros a comparar\n");
                }
            }

            else if(opcion == 8)
            {
                Limpiar();
                Console.WriteLine("Salida del programa con exito");
                break;
            }

            else
            {
                Console.WriteLine("No disponemos de esta opcion\n");
            }
        
        } while (opcion != 8);
    }
}