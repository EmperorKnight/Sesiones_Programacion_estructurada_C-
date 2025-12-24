using System;
using System.Collections.Generic;

class Grafo
{
    // Uso de diccionario: clave (persona) -> valor (lista de amigos)
    private Dictionary<string, List<string>> amigos = new Dictionary<string, List<string>>();

    // Agregar persona (nodo)
    public void AgregarPersona(string nombre)
    {
        // El parámetro debe ser string nombre
        if (!amigos.ContainsKey(nombre))
        {
            amigos[nombre] = new List<string>();
            Console.WriteLine($"\nPersona '{nombre}' agregada a la red.");
        }
        else
        {
            Console.WriteLine($"\nLa persona '{nombre}' ya existe en la red.");
        }
    }

    // Conectar dos personas (arista no dirigida)
    public void Conectar(string p1, string p2)
    {
        if (string.IsNullOrWhiteSpace(p1) || string.IsNullOrWhiteSpace(p2))
        {
            Console.WriteLine("\nLos nombres de las personas no pueden estar vacíos.");
            return;
        }

        if (!amigos.ContainsKey(p1) || !amigos.ContainsKey(p2))
        {
            Console.WriteLine($"\nError: Una o ambas personas no existen en la red. Asegúrese de que '{p1}' y '{p2}' hayan sido agregados.");
            return;
        }

        // Evitar que una persona sea amiga de sí misma
        if (p1.Equals(p2, StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("\nError: No puedes conectarte contigo mismo.");
            return;
        }

        // Verificar si ya son amigos
        if (!amigos[p1].Contains(p2))
        {
            // Conexión bidireccional (p1 -> p2)
            amigos[p1].Add(p2);
            // Conexión bidireccional (p2 -> p1)
            amigos[p2].Add(p1);
            Console.WriteLine($"\nConexión establecida entre '{p1}' y '{p2}'.");
        }
        else
        {
            Console.WriteLine($"\n'{p1}' y '{p2}' ya son amigos.");
        }
    }

    // Mostrar todas las conexiones
    public void MostrarConexiones()
    {
        if (amigos.Count == 0)
        {
            Console.WriteLine("\nLa red de amistades está vacía.");
            return;
        }
        Console.WriteLine("\n--- Red de Amistades ---");
        foreach (var persona in amigos)
        {
            Console.Write($"{persona.Key}: ");
            if (persona.Value.Count == 0)
            {
                Console.WriteLine("Sin amigos");
            }
            else
            {
                Console.WriteLine(string.Join(", ", persona.Value));
            }
        }
        Console.WriteLine("-------------------------");
    }

    // Recorrido completo (BFS - Breadth-First Search)
    public void RecorrerGrafo(string inicio)
    {
        if (string.IsNullOrWhiteSpace(inicio) || !amigos.ContainsKey(inicio))
        {
            Console.WriteLine($"\nError: La persona de inicio '{inicio}' no existe en la red o el nombre está vacío.");
            return;
        }

        Console.WriteLine($"\nRecorrido (BFS) desde {inicio}:");
        var visitados = new HashSet<string>();
        var cola = new Queue<string>();

        cola.Enqueue(inicio);
        visitados.Add(inicio);

        while (cola.Count > 0)
        {
            string actual = cola.Dequeue();
            Console.Write(actual + " -- ");

            foreach (var amigo in amigos[actual])
            {
                if (!visitados.Contains(amigo))
                {
                    visitados.Add(amigo);
                    cola.Enqueue(amigo);
                }
            }
        }
        Console.WriteLine();
    }
}

class GrafoAmistades
{
    static void Main()
    {
        Grafo red = new Grafo();
        int opcion;

        do
        {
            Console.WriteLine("\n=======================");
            Console.WriteLine("  Menú de Opciones");
            Console.WriteLine("=======================");
            Console.WriteLine("1. Agregar persona");
            Console.WriteLine("2. Conectar personas");
            Console.WriteLine("3. Mostrar red");
            Console.WriteLine("4. Recorrer grafo (BFS)");
            Console.WriteLine("5. Salir");
            Console.Write("\nIntroduzca su decisión (1-5): ");

            // Intenta leer la opción
            if (int.TryParse(Console.ReadLine(), out opcion))
            {
                switch (opcion)
                {
                    case 1:
                        Console.Write("Nombre de la persona: ");
                        string nuevaPersona = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrWhiteSpace(nuevaPersona))
                        {
                            red.AgregarPersona(nuevaPersona);
                        }
                        else
                        {
                            Console.WriteLine("\nEl nombre de la persona no puede estar vacío.");
                        }
                        break;
                    case 2:
                        Console.Write("Primera persona: ");
                        string p1 = Console.ReadLine()?.Trim();
                        Console.Write("Segunda persona: ");
                        string p2 = Console.ReadLine()?.Trim();
                        red.Conectar(p1, p2);
                        break;
                    case 3:
                        red.MostrarConexiones();
                        break;
                    case 4:
                        Console.Write("Persona de inicio para el recorrido: ");
                        string inicioRecorrido = Console.ReadLine()?.Trim();
                        red.RecorrerGrafo(inicioRecorrido);
                        break;
                    case 5:
                        Console.Clear();
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("\nOpción no válida. Por favor, intente de nuevo.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("\nEntrada no válida. Por favor, introduzca un número.");
                opcion = 0; // Para asegurar que el bucle continúe si la entrada es inválida
            }
        } while (opcion != 5);
    }
}