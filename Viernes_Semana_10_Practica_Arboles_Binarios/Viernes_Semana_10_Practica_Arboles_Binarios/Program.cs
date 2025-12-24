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
            Console.WriteLine($"Raiz insertado con exito {nombre}");
        }
        else
        {
            InsertarRecursivo(Raiz, nuevo);
        }
    }

    private void InsertarRecursivo(Nodo actual, Nodo nuevo)
    {
        if(string.Compare(nuevo.Nombre, actual.Nombre, true) < 0)
        {
            if(actual.Izquierdo == null)
            {
                actual.Izquierdo = nuevo;
                Console.WriteLine(actual.Izquierdo);
            }
            else
            {
                InsertarRecursivo(actual.Izquierdo, nuevo);
            }
        }
        else if(string.Compare(nuevo.Nombre, actual.Nombre, true) > 0)
        {
            if(actual.Derecho == null)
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
        if(actual == null)
        {
            return false;
        }
        if(actual.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }
        
        if(string.Compare(nombre, actual.Nombre, true) < 0)
        {
            return BuscarRecursivo(actual.Izquierdo, nombre);
        }
        else
        {
            return BuscarRecursivo(actual.Derecho, nombre);
        }
    }

    public void MostrarPreOrden(Nodo nodo)
    {
        if(nodo != null)
        {
            Console.WriteLine(nodo.Nombre);
            MostrarPreOrden(nodo.Izquierdo);
            MostrarPreOrden(nodo.Derecho);
        }
    }

    public void MostrarInOrden(Nodo nodo)
    {
        if(nodo != null)
        {
            MostrarInOrden(nodo.Izquierdo);
            Console.WriteLine(nodo.Nombre);
            MostrarInOrden(nodo.Derecho);
        }
    }

    public void MostrarPostOrden(Nodo nodo)
    {
        if(nodo != null)
        {
            MostrarPostOrden(nodo.Izquierdo);
            MostrarPostOrden(nodo.Derecho);
            Console.WriteLine(nodo.Nombre);
        }
    }
}

class ArbolBinarioBusqueda
{
    static void Esperar()
    {
        Console.ReadKey();
    }

    static void Main(string[] args)
    {
        ArbolBinario arbol = new ArbolBinario();
        int opcion;
        string nombre;

        do
        {
            Console.Clear();
            Console.WriteLine("Directorio de estudiantes: ");
            Console.WriteLine("1 = Insertar estudiante");
            Console.WriteLine("2 = Buscar estudiante");
            Console.WriteLine("3 = Mostrar nombres (PreOrden)");
            Console.WriteLine("4 = Mostrar nombres (InOrden = alfabeticamente");
            Console.WriteLine("5 = Mostrar nombres (PostOrden)");
            Console.WriteLine("6 = Verificar si el arbol esta vacio");
            Console.WriteLine("7 = Salir del programa");
            Console.Write("\nIntroduzca su decision: ");
            opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    {
                        Console.Write("Escriba el nombre del estudiante a insertar: ");
                        nombre = Console.ReadLine().Trim();
                        arbol.Insertar(nombre);
                        Esperar();
                        break;
                    }

                case 2:
                    {
                        Console.Write("Escriba el nombre del estudiante a buscar: ");
                        nombre = Console.ReadLine().Trim();
                        bool encontrado = arbol.Buscar(nombre);
                        if (encontrado)
                        {
                            Console.WriteLine("Estudiante encontrado");
                        }
                        else
                        {
                            Console.WriteLine("Estudiante no encontrado");
                        }
                        Esperar();
                        break;
                    }

                case 3:
                    {
                        if (arbol.EstaVacio())
                        {
                            Console.WriteLine("El arbol esta vacio");
                        }
                        else
                        {
                            Console.WriteLine("Nombres en PreOrden:");
                            arbol.MostrarPreOrden(arbol.Raiz);
                        }
                        Esperar();
                        break;
                    }

                case 4:
                    {
                        if (arbol.EstaVacio())
                        {
                            Console.WriteLine("El arbol esta vacio");
                        }
                        else
                        {
                            Console.WriteLine("Nombres en InOrden:");
                            arbol.MostrarInOrden(arbol.Raiz);
                        }
                        Esperar();
                        break;
                    }

                case 5:
                    {
                        if (arbol.EstaVacio())
                        {
                            Console.WriteLine("El arbol esta vacio");
                        }
                        else
                        {
                            Console.WriteLine("Nombres en PostOrden:");
                            arbol.MostrarPostOrden(arbol.Raiz);
                        }
                        Esperar();
                        break;
                    }

                case 6:
                    {
                        if (arbol.EstaVacio())
                        {
                            Console.WriteLine("El arbol esta vacio");
                        }
                        else
                        {
                            Console.WriteLine("El arbol no esta vacio");
                        }
                        Esperar();
                        break;
                    }

                case 7:
                    {
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    }
            }
        } while (opcion != 7);
    }
}