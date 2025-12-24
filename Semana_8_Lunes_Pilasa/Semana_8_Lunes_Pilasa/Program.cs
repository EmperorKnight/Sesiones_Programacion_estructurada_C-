using System;
using System.Collections.Generic;
using System.Linq.Expressions;

public class Pilas
{
    static void Limpiar()
    {
        Console.Clear();
    }

    static void Regresar()
    {
        Console.Write("\nPresione ENTER para regresar al menu principal");
        Console.ReadKey();
    }

    static void Main(string[] args)
    {
        int opcion;
        string url;
        Stack<string> historial = new Stack<string>();

        do
        {
            Limpiar();
            Console.WriteLine("1 = Avanzar a la siguiente pagina web");
            Console.WriteLine("2 = Retroceder a la pagina anterior");
            Console.WriteLine("3 = Mostrar la pagina actual");
            Console.WriteLine("4 = Mostrar la cantidad de paginas visitadas");
            Console.WriteLine("5 = Eliminar el historial de paginas visitadas");
            Console.WriteLine("6 = Mostrar todas las paginas web visitadas");
            Console.WriteLine("7 = Salir del navegador web");
            Console.Write("\nIntroduzca su decision: ");
            while (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Debe introducir un numero entero. Intentelo de nuevo");
                Console.Write("\nIntroduzca su decision: ");
            }

            switch (opcion)
            {
                case 1:
                    Limpiar();
                    while (true)
                    {
                        Console.Write("Ingrese una pagina web: ");
                        url = Console.ReadLine();
                        if(string.IsNullOrEmpty(url) || string.IsNullOrWhiteSpace(url))
                        {
                            Console.WriteLine("No debe dejar vacio este campo. Intentelo de nuevo\n");
                        }
                        else
                        {
                            historial.Push(url);
                            Console.WriteLine("\nPagina web guardada con exito");
                            break;
                        }
                    }
                    Regresar();
                    break;

                case 2:
                    Limpiar();
                    if(historial.Count > 0)
                    {
                        Console.WriteLine($"La pagina anterior es: {historial.Pop()}");
                    }
                    else
                    {
                        Console.WriteLine("El historial esta vacio");
                    }
                    Regresar();
                    break;

                case 3:
                    Limpiar();
                    if(historial.Count > 0)
                    {
                        Console.WriteLine($"La pagina actual es: {historial.Peek()}");
                    }
                    else
                    {
                        Console.WriteLine("El historial esta vacio");
                    }
                    Regresar();
                    break;

                case 4:
                    Limpiar();
                    if(historial.Count > 0)
                    {
                        Console.WriteLine($"Ha visitado un total de {historial.Count} paginas web");
                    }
                    else
                    {
                        Console.WriteLine("No ha visitado ninguna pagina anteriormente");
                    }

                    Regresar();
                    break;

                case 5:
                    Limpiar();
                    if(historial.Count > 0)
                    {
                        historial.Clear();
                        Console.WriteLine("Historial eliminado con exito");
                    }
                    else
                    {
                        Console.WriteLine("No hay paginas web a eliminar");
                    }
                    Regresar();
                    break;

                case 6:
                    Limpiar();
                    if (historial.Count > 0)
                    {
                        int num = 0;
                        Console.WriteLine("==== Historial web completo ====");
                        foreach (var a in historial)
                        {
                            num++;
                            Console.WriteLine($"Pagina #{num}: {a}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Sin paginas web que mostrar");
                    }
                    Regresar();
                    break;

                case 7:
                     Limpiar();
                     Console.WriteLine("Salida del navegador con exito");
                     break;

                default:
                     Console.WriteLine("No disponemos de la opcion que introdujo. Intentelo de nuevo");
                     Regresar();
                     break;
            }

        } while (opcion != 7);
    }
}