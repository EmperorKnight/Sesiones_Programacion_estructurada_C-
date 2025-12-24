using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;


//El personal de soporte debe (Versión 1):

//Ver el catálogo de software actualizado.
//Agregar nuevos programas que se instalen.
//Eliminar versiones obsoletas.
//Consultar si un programa en específico está disponible.
//Modificar el nombre de un programa

public class Listas_dinamicas
{
    static string ruta = "Catalogo de programas.txt";
    static string contenido = "------- Catalogo de programas instalados --------";

    static void Continuar()
    {
        Console.Write("\nPresione cualquier tecla para continuar.... ");
        Console.ReadKey();
    }

    static void Inicializar_archivoTXT()
    {
        if(!File.Exists(ruta))
        {
            File.WriteAllText(ruta, contenido + "\n");
        }
    }

    static void Guardar_archivoTXT(ref List<string> Catalogo)
    {
        int i = 0;

        File.WriteAllText(ruta, contenido + Environment.NewLine);

        foreach (string item in Catalogo)
        {
            i++;
            string program = $"Programa #{i}: {item}";
            File.AppendAllText(ruta, program + Environment.NewLine);
        }

        Console.WriteLine($"Informacion sobre programas instalados en el archivo '{ruta}'\n");
    }

    static void Inicializar_en_lista(ref List<string> Catalogo)
    {
        string[] lineas = File.ReadAllLines(ruta);
        foreach(string item in lineas)
        {
            if (!string.IsNullOrWhiteSpace(item) && item.Trim() != contenido)
            {
                string itemL = item.Substring(item.IndexOf(':') + 1).Trim();
                Catalogo.Add(itemL);
            }
        }
    }

    static void Main(string[] args)
    {
        List<string> Catalogo = new List<string>();
        int opcion;
        Inicializar_archivoTXT();
        Inicializar_en_lista(ref Catalogo);

        do
        {
            Console.Clear();
            Console.WriteLine("1 = Ver el catalogo actualizado");
            Console.WriteLine("2 = Agregar nuevos programas a instalar");
            Console.WriteLine("3 = Eliminar versiones obsoletas");
            Console.WriteLine("4 = Consultar programa");
            Console.WriteLine("5 = Modificar el nombre de un programa");
            Console.WriteLine("6 = Salir del programa");
            Console.Write("\nIntroduzca su decision: ");
            while (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Debe introducir un numero entero. Intentelo de nuevo");
                Console.Write("\nIntroduzca su decision: ");
            }

            switch (opcion)
            {
                case 1:
                    {
                        if (Catalogo.Count > 0)
                        {
                            Console.Clear();
                            int i = 0;
                            Console.WriteLine($"Hay un total de {Catalogo.Count:N} programas instalados\n");
                            Console.WriteLine(contenido + "\n");
                            foreach (string item in Catalogo)
                            {
                                i++;
                                Console.WriteLine($"Programa #{i}: {item}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("El catalogo no contiene programas instalados");
                        }
                        Continuar();
                        break;
                    }

                case 2:
                    {
                        Console.Clear();
                        Console.WriteLine("------- Bienvenido al apartado de agregar nuevos programas a instalar --------");
                        while (true)
                        {
                            bool exterior1 = false;
                            Console.Write("Escriba el programa a instalar: ");
                            string programa = Console.ReadLine().Trim().ToLower();
                            if (string.IsNullOrEmpty(programa) || string.IsNullOrWhiteSpace(programa))
                            {
                                Console.WriteLine("No debe dejar en blanco este campo. Intentelo de nuevo\n");
                                continue;
                            }
                            else
                            {
                                if (Catalogo.Contains(programa))
                                {
                                    Console.WriteLine("Este programa ya esta instalado\n");
                                    while (true)
                                    {
                                        Console.Write("Desea salir o continuar instalando? (salir/continuar): ");
                                        string dec = Console.ReadLine().Trim().ToLower();
                                        if (dec == "continuar")
                                        {
                                            Console.WriteLine("OK\n");
                                            exterior1 = true;
                                        }
                                        else if (dec == "salir")
                                        {
                                            Console.WriteLine("OK. Saliendo del apartado");
                                        }
                                        else
                                        {
                                            Console.WriteLine("No disponemos de esta opcion. Intentelo de nuevo\n");
                                            continue;
                                        }
                                        break;
                                    }

                                    if (exterior1 == true)
                                    {
                                        continue;
                                    }
                                    else
                                    {
                                        break;
                                    }
                                }
                                else
                                {
                                    Catalogo.Add(programa);
                                    Console.WriteLine("Programa agregado con exito");
                                    while (true)
                                    {
                                        Console.Write("\nDesea salir o continuar instalando? (salir/continuar): ");
                                        string dec = Console.ReadLine().Trim().ToLower();
                                        if (dec == "continuar")
                                        {
                                            Console.WriteLine("OK\n");
                                            exterior1 = true;
                                        }
                                        else if (dec == "salir")
                                        {
                                            Console.WriteLine("OK. Saliendo del apartado");
                                        }
                                        else
                                        {
                                            Console.WriteLine("No disponemos de esta opcion. Intentelo de nuevo\n");
                                            continue;
                                        }
                                        break;
                                    }

                                    if (exterior1 == true)
                                    {
                                        continue;
                                    }
                                    else
                                    {
                                        break;
                                    }
                                }
                            }
                        }
                        Continuar();
                        break;
                    }

                case 3:
                    {
                        if (Catalogo.Count > 0)
                        {
                            Console.Clear();
                            Console.WriteLine("------- Bienvenido al apartado de eliminar programas obsoletas --------");
                            while (true)
                            {
                                bool exterior = false;
                                Console.Write("Escriba el programa a eliminar: ");
                                string programaEliminar = Console.ReadLine()?.Trim().ToLower();
                                if (string.IsNullOrEmpty(programaEliminar) || string.IsNullOrWhiteSpace(programaEliminar))
                                {
                                    Console.WriteLine("No debe dejar en blanco este campo. Intentelo de nuevo\n");
                                    continue;
                                }
                                else
                                {
                                    if (Catalogo.Contains(programaEliminar))
                                    {
                                        while (true)
                                        {
                                            Console.Write("Desea eliminar este programa? (si/no): ");
                                            string decision = Console.ReadLine().Trim().ToLower();
                                            if (decision == "si" || decision == "s")
                                            {
                                                Catalogo.Remove(programaEliminar);
                                                Console.WriteLine("Programa eliminado con exito");
                                                while (true)
                                                {
                                                    Console.Write("\nDesea salir o continuar eliminando? (salir/continuar): ");
                                                    string dec = Console.ReadLine().Trim().ToLower();
                                                    if (dec == "continuar")
                                                    {
                                                        Console.WriteLine("OK\n");
                                                        exterior = true;
                                                    }
                                                    else if (dec == "salir")
                                                    {
                                                        Console.WriteLine("OK. Saliendo del apartado");
                                                    }
                                                    else
                                                    {
                                                        Console.WriteLine("No disponemos de esta opcion. Intentelo de nuevo");
                                                        continue;
                                                    }
                                                    break;
                                                }
                                            }
                                            else if (decision == "no" || decision == "n")
                                            {
                                                Console.WriteLine("OK");
                                            }
                                            else
                                            {
                                                Console.WriteLine("Debe introducir una de las dos opciones que disponemos. Intentelo de nuevo\n");
                                                continue;
                                            }
                                            break;
                                        }

                                        if (exterior == true)
                                        {
                                            continue;
                                        }
                                        else
                                        {
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Lo sentimos no encontramos este programa");
                                    }
                                }
                                break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("No hay programas por eliminar");
                        }
                        Continuar();
                        break;
                    }

                case 4:
                    {
                        if (Catalogo.Count > 0)
                        {
                            Console.Clear();
                            Console.WriteLine("------- Bienvenido al apartado de consultar programas --------");
                            while (true)
                            {
                                Console.Write("Escriba el programa a consultar: ");
                                string programaBuscar = Console.ReadLine().Trim().ToLower();
                                if (string.IsNullOrEmpty(programaBuscar) || string.IsNullOrWhiteSpace(programaBuscar))
                                {
                                    Console.WriteLine("No debe dejar en blanco este campo. Intentelo de nuevo\n");
                                    continue;
                                }
                                else
                                {
                                    if (Catalogo.Contains(programaBuscar))
                                    {
                                        Console.WriteLine($"\nPrograma encontrado: {programaBuscar}");
                                    }
                                    else
                                    {
                                        Console.WriteLine($"\nEl programa '{programaBuscar}' no existe en el catalogo");
                                    }
                                    break;
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("El catalogo esta vacio");
                        }
                        Continuar();
                        break;
                    }

                case 5:
                    {
                        if (Catalogo.Count > 0)
                        {
                            Console.Clear();
                            Console.WriteLine("------- Bienvenido al apartado de modificar nombres de los programas --------");
                            while (true)
                            {
                                bool exterior3 = false;
                                Console.Write("Escriba el nombre del programa a modificar: ");
                                string programaModificar = Console.ReadLine()?.Trim().ToLower();
                                if (string.IsNullOrEmpty(programaModificar) || string.IsNullOrWhiteSpace(programaModificar))
                                {
                                    Console.WriteLine("No debe dejar en blanco este campo. Intentelo de nuevo\n");
                                    continue;
                                }
                                else
                                {
                                    if (Catalogo.Contains(programaModificar))
                                    {
                                        for (int j = 0; j < Catalogo.Count; j++)
                                        {
                                            if (Catalogo[j] == programaModificar)
                                            {
                                                while (true)
                                                {
                                                    Console.Write("Escriba el nuevo nombre: ");
                                                    string nuevoNombre = Console.ReadLine().Trim().ToLower();
                                                    if (string.IsNullOrEmpty(nuevoNombre) || string.IsNullOrWhiteSpace(nuevoNombre))
                                                    {
                                                        Console.WriteLine("No debe dejar en blanco este campo. Intentelo de nuevo\n");
                                                        continue;
                                                    }
                                                    else
                                                    {
                                                        Catalogo[j] = nuevoNombre;
                                                        Console.WriteLine("Nombre del programa modificado\n");
                                                        while (true)
                                                        {
                                                            Console.Write("Desea salir o continuar modificando? (salir/continuar): ");
                                                            string task = Console.ReadLine().Trim().ToLower();
                                                            if (task == "continuar")
                                                            {
                                                                Console.WriteLine("OK\n");
                                                                exterior3 = true;
                                                            }
                                                            else if (task == "salir")
                                                            {
                                                                Console.WriteLine("Saliendo del apartado");
                                                            }
                                                            else
                                                            {
                                                                Console.WriteLine("No disponemos de esta opcion. Intentelo de nuevo");
                                                                continue;
                                                            }
                                                            break;
                                                        }
                                                    }
                                                    break;
                                                }
                                            }
                                            break;
                                        }
                                    }

                                    if (exterior3 == true)
                                    {
                                        continue;
                                    }
                                    else
                                    {
                                        break;
                                    }
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("El catalogo de programas esta vacio");
                        }
                        Continuar();
                        break;
                    }

                case 6:
                    {
                        Console.Clear();
                        Guardar_archivoTXT(ref Catalogo);
                        Console.WriteLine("Salida del programa con exito");
                        break;
                    }
            }
        } while (opcion != 6);
    }
}