using System;
using System.Runtime;

class Nodo
{
    public string Nombre;
    public Nodo Izquierdo;
    public Nodo Derecho;

    public Nodo(string nombre)
    {
        Nombre = nombre;
        Izquierdo = null;
        Derecho = null;
    }
}

class ArbolBinario
{
    public Nodo Raiz;

    public bool EstaVacio()
    {
        return Raiz == null;
    }

    public void Insertar(string nombre)
    {
        Nodo nuevo = new Nodo(nombre);
        if (EstaVacio())
        {
            Raiz = nuevo;
            Console.WriteLine($"La ciudad '{nombre}' fue agregada al arbol");
        }
        else
        {
            InsertarRecursivo(Raiz, nuevo);
        }
    }

    private void InsertarRecursivo(Nodo actual, Nodo nuevo)
    {
        if (string.Compare(nuevo.Nombre, actual.Nombre, true) < 0)
        {
            if (actual.Izquierdo == null)
            {
                actual.Izquierdo = nuevo;
                Console.WriteLine(actual.Izquierdo);
            }
            else
            {
                InsertarRecursivo(actual.Izquierdo, nuevo);
            }
        }
        else if (string.Compare(nuevo.Nombre, actual.Nombre, true) > 0)
        {
            if (actual.Derecho == null)
            {
                actual.Derecho = nuevo;
                Console.WriteLine(actual.Derecho);
            }
            else
            {
                InsertarRecursivo(actual.Derecho, nuevo);
            }
        }
        else
        {
            Console.WriteLine("El nombre ya existe en el árbol.");
        }
    }

    public bool Buscar(string nombre)
    {
        return BuscarRecursivo(Raiz, nombre);
    }

    private bool BuscarRecursivo(Nodo actual, string nombre)
    {
        if (actual == null)
        {
            return false;
        }
        if (actual.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (string.Compare(nombre, actual.Nombre, true) < 0)
        {
            return BuscarRecursivo(actual.Izquierdo, nombre);
        }
        else
        {
            return BuscarRecursivo(actual.Derecho, nombre);
        }
    }

    public void MostrarInOrden(Nodo nodo)
    {
        if (nodo != null)
        {
            MostrarInOrden(nodo.Izquierdo);
            Console.WriteLine(nodo.Nombre);
            MostrarInOrden(nodo.Derecho);
        }
    }
}

class Grafo
{
    // Diccionario: persona → lista de amigos
    private Dictionary<string, List<string>> ciudades = new Dictionary<string, List<string>>();

    // 1. Agregar persona (nodo)
    public void Agregar(string ciudad)
    {
        if (!ciudades.ContainsKey(ciudad))
        {
            ciudades[ciudad] = new List<string>();
            Console.WriteLine($"La ciudad '{ciudad}' fue agregada a la red.");
        }
        else
        {
            Console.WriteLine($"La ciudad '{ciudad}' ya existe en la red.");
        }
    }

    // 2. Conectar dos personas (arista no dirigida)
    public void Conectar(string c1, string c2)
    {
        if (!ciudades.ContainsKey(c1) || !ciudades.ContainsKey(c2))
        {
            Console.WriteLine("Una o ambas ciudades no existen en la red.");
            return;
        }

        if (!ciudades[c1].Contains(c2))
        {
            ciudades[c1].Add(c2);
            Console.WriteLine($"'{c1}' y '{c2}' ahora estan conectadas.");
        }
        else
        {
            Console.WriteLine($"'{c1}' y '{c2}' ya estaban conectados.");
        }
    }

    // 3. Mostrar todas las conexiones
    public void MostrarConexiones()
    {
        foreach (var city in ciudades)
        {
            Console.Write($"{city.Key}: ");
            Console.WriteLine(string.Join(", ", city.Value));
        }
    }
}

class Principal
{
    static void Esperar()
    {
        Console.ReadKey();
    }
    static void Main(string[] args)
    {
        ArbolBinario arbol = new ArbolBinario();
        Grafo red = new Grafo();
        int opcion;
        string nombre;

        do
        {
            Console.Clear();
            Console.WriteLine("===== MENU DE OPCIONES =====");
            Console.WriteLine("1 = Insertar Ciudad");
            Console.WriteLine("2 = Buscar ciudad");
            Console.WriteLine("3 = Conectar ciudades");
            Console.WriteLine("4 = Mostrar ciudades (InOrden = alfabeticamente");
            Console.WriteLine("5 = Mostrar conexiones entre ciudades");
            Console.WriteLine("6 = Verificar si la base de datos esta vacio");
            Console.WriteLine("7 = Mostrar todo");
            Console.WriteLine("8 = Salir del programa");
            Console.Write("\nIntroduzca su decision: ");
            opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    {
                        Console.Clear();
                        Console.Write("Escriba el nombre de la ciudad a insertar: ");
                        nombre = Console.ReadLine().Trim();
                        arbol.Insertar(nombre);
                        red.Agregar(nombre);
                        Esperar();
                        break;
                    }

                case 2:
                    {
                        Console.Clear();
                        Console.Write("Escriba el nombre de la ciudad a buscar: ");
                        nombre = Console.ReadLine().Trim();
                        bool encontrado = arbol.Buscar(nombre);
                        if (encontrado)
                        {
                            Console.WriteLine("Ciudad encontrada");
                        }
                        else
                        {
                            Console.WriteLine("Ciudad no encontrada");
                        }
                        Esperar();
                        break;
                    }

                case 3:
                    {
                        Console.Clear();
                        Console.Write("Escriba el nombre de la primera ciudad a conectar: ");
                        string ciudad1 = Console.ReadLine().Trim();
                        Console.Write("Escriba el nombre de la segunda ciudad a conectar: ");
                        string ciudad2 = Console.ReadLine().Trim();
                        red.Conectar(ciudad1, ciudad2);
                        Esperar();
                        break;
                    }

                case 4:
                    {
                        Console.Clear();
                        if (arbol.EstaVacio())
                        {
                            Console.WriteLine("La base de datos esta vacio");
                        }
                        else
                        {
                            Console.WriteLine("Ciudades en InOrden:");
                            arbol.MostrarInOrden(arbol.Raiz);
                        }
                        Esperar();
                        break;
                    }

                case 5:
                    {
                        Console.Clear();
                        Console.WriteLine("Conexiones entre ciudades:\n ");
                        red.MostrarConexiones();
                        Esperar();
                        break;
                    }

                case 6:
                    {
                        Console.Clear();
                        if (arbol.EstaVacio())
                        {
                            Console.WriteLine("La base de datos esta vacio");
                        }
                        else
                        {
                            Console.WriteLine("La base de datos no esta vacio");
                        }
                        Esperar();
                        break;
                    }

                case 7:
                    {
                        Console.Clear();
                        Console.WriteLine("Ciudades (Arbol - InOrder): ");
                        arbol.MostrarInOrden(arbol.Raiz);
                        Console.WriteLine("\nRutas (Grafo): ");
                        red.MostrarConexiones();
                        Esperar();
                        break;
                    }

                case 8:
                    {
                        Console.Clear();
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    }
            }
        } while (opcion != 8);
    }
}