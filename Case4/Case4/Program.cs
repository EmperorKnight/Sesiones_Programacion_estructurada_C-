using System;
public class Case4
{
    static void Limpiar()
    {
        Console.Clear();
    }

    static void Main(string[] args)
    {
        string[] nombres = new string[5];
        double[] notas = new double[5];

        while(true)
        {
            Limpiar();
            Console.WriteLine("=== BIENVENIDO ===");
            Console.WriteLine("1 = Agregar estudiante");
            Console.WriteLine("2 = Mostrar todos los registros");
            Console.WriteLine("3 = Buscar un estudiante por nombre");
            Console.WriteLine("4 = Actualizar nota de un estudiante");
            Console.WriteLine("5 = Borrar un registro");
            Console.WriteLine("6 = Salir del programa");
            Console.Write("\nIntroduzca su decision: ");
            
            if (!int.TryParse(Console.ReadLine(), out int decision))
            {
                Console.WriteLine("Debe introducir un numero entero. Intentelo de nuevo");
                Console.ReadKey();
            }
            else
            {
                if (decision == 1)
                {
                    Limpiar();
                    int i = 0;
                    Console.WriteLine("=== Bienvenido al apartado de registro ===\n");
                    while (i < nombres.Length)
                    {
                        try
                        {
                            Console.Write($"Escriba el nombre del estudiante #{i+1}: ");
                            nombres[i] = Console.ReadLine().ToUpper();
                            Console.Write($"Ingrese la nota del estudiante #{i+1}: ");
                            double nota = Convert.ToDouble(Console.ReadLine());
                            notas[i] = nota;
                            Console.WriteLine(" ");
                            i++;
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Debe introducir un numero real. Intentelo de nuevo\n");
                            Console.ReadKey();
                        }
                    }

                    Console.WriteLine("\nEstudiantes registrados con exito");

                    Console.Write("\nPresione ENTER para regresar al menu principal.... ");
                    Console.ReadKey();
                }

                else if (decision == 2)
                {
                    Limpiar();
                    if (nombres == null || nombres.Length == 0 || nombres.All(n => string.IsNullOrWhiteSpace(n)))
                    {
                        Console.WriteLine("=== No hay ningun estudiante registrado ===");
                        Console.WriteLine("\nPresione ENTER para regresar al menu principal.... ");
                        Console.ReadKey();
                    }
                    else
                    {
                        Console.WriteLine("=== Registros de los estudiantes ===\n");
                        Console.WriteLine("Nombres          Notas");
                        Console.WriteLine("---------------- ---------");
                        for (int i = 0; i < nombres.Length; i++)
                        {
                            if (nombres[i] != null)
                            {
                                Console.WriteLine($"{nombres[i],-17} {notas[i],-17}");
                            }
                        }

                        Console.Write("\nPresione ENTER para regresar al menu principal.... ");
                        Console.ReadKey();
                    }
                }

                else if (decision == 3)
                {
                    Limpiar();
                    if (nombres == null || nombres.Length == 0 || nombres.All(n => string.IsNullOrWhiteSpace(n)))
                        {
                        Console.WriteLine("=== No hay ningun estudiante registrado ===");
                        Console.WriteLine("\nPresione ENTER para regresar al menu principal.... ");
                        Console.ReadKey();
                    }
                    else
                    {
                        Console.WriteLine("=== Bienvenido al apartado de busqueda por nombre ===\n");
                        Console.Write("Escriba el nombre del estudiante a buscar: ");
                        string nombre = Console.ReadLine().ToUpper();

                        if (!nombres.Contains(nombre))
                        {
                            Console.WriteLine("=== No hay registros de este estudiante ===");
                        }
                        else
                        {
                            for (int i = 0; i < nombres.Length; i++)
                            {
                                if (nombres[i] == nombre)
                                {
                                    Console.WriteLine($"Nombre del estudiante: {nombres[i]}");
                                    Console.WriteLine($"Nota del estudiante: {notas[i]}");
                                    break;
                                }
                            }
                        }

                        Console.Write("\nPresione ENTER para regresar al menu principal.... ");
                        Console.ReadKey();
                    }
                }

                else if (decision == 4)
                {
                    Limpiar();
                    if (nombres == null || nombres.Length == 0 || nombres.All(n => string.IsNullOrWhiteSpace(n)))
                    {
                        Console.WriteLine("=== No hay ningun estudiante registrado ===");
                        Console.WriteLine("\nPresione ENTER para regresar al menu principal.... ");
                        Console.ReadKey();
                    }
                    else
                    {
                        Console.WriteLine("=== Bienvenido al apartado de actualizar nota de un estudiante ===\n");
                        Console.Write("Escriba el nombre del estudiante a buscar: ");
                        string nombre = Console.ReadLine().ToUpper();

                        if (!nombres.Contains(nombre))
                        {
                            Console.WriteLine("=== No hay registros de este estudiante ===");
                        }
                        else
                        {
                            int j = 0;
                            while (true)
                            {
                                if (nombres[j] == nombre)
                                {
                                    Console.WriteLine($"Nombre del estudiante: {nombres[j]}");
                                    Console.WriteLine($"Nota del estudiante: {notas[j]}");

                                    Console.Write("\nIntroduzca la nueva nota del estudiante: ");
                                    if (!double.TryParse(Console.ReadLine(), out double nueva_nota))
                                    {
                                        Console.WriteLine("Debe introducir un numero real. Intentelo de nuevo");
                                        Console.Write("\nIntroduzca la nueva nota del estudiante: ");
                                    }
                                    else
                                    {
                                        notas[j] = nueva_nota;
                                        Console.WriteLine("\nNota Actualizada con exito");
                                    }
                                    break;
                                }
                                j++;
                            }
                        }

                        Console.Write("\nPresione ENTER para regresar al menu principal.... ");
                        Console.ReadKey();
                    }
                }

                else if (decision == 5)
                {
                    Limpiar();
                    if (nombres == null || nombres.Length == 0 || nombres.All(n => string.IsNullOrWhiteSpace(n)))
                    {
                        Console.WriteLine("=== No hay ningun estudiante registrado ===");
                        Console.WriteLine("\nPresione ENTER para regresar al menu principal.... ");
                        Console.ReadKey();
                    }
                    else
                    {
                        Console.WriteLine("=== Bienvenido al apartado de eliminar registrado ===\n");
                        Console.Write("Escriba el nombre del estudiante a buscar: ");
                        string nombre = Console.ReadLine().ToUpper();

                        if (!nombres.Contains(nombre))
                        {
                            Console.WriteLine("=== No hay registros de este estudiante ===");
                        }
                        else
                        {
                            int j = 0;
                            while (true)
                            {
                                if (nombres[j] == nombre)
                                {
                                    Console.WriteLine($"Nombre del estudiante: {nombres[j]}");
                                    Console.WriteLine($"Nota del estudiante: {notas[j]}");

                                    Console.Write("\nEliminar registro? (si/no)?: ");
                                    string confirmacion = Console.ReadLine().ToLower();
                                    if (confirmacion == "si")
                                    {
                                        nombres[j] = null;
                                        notas[j] = 0.00;
                                        Console.WriteLine("\nRegistro Eliminado con exito");
                                    }
                                    else
                                    {
                                        Console.WriteLine("\nOk");
                                    }
                                    break;
                                }
                                j++;
                            }
                        }

                        Console.Write("\nPresione ENTER para regresar al menu principal.... ");
                        Console.ReadKey();
                    }
                }

                else if(decision == 6)
                {
                    Limpiar();
                    Console.WriteLine("=== Salida del programa con exito ===");
                    break;
                }

                else
                {
                    Console.WriteLine("No disponemos de esta opcion");
                    Console.ReadKey();
                }
            }
        }
    }
}