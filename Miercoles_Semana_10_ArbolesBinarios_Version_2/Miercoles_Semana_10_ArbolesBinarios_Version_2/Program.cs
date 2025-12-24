using System;

public class Nodo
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

public class ArbolBinario_Version_2
{
    static void Main(string[] args)
    {
        Nodo raiz = null;
        raiz = Insertar(raiz, "Carlos");
        raiz = Insertar(raiz, "Ana");
        raiz = Insertar(raiz, "Luis");
        raiz = Insertar(raiz, "Tatiana");
        raiz = Insertar(raiz, "Jorge");

        Console.WriteLine("En InOrden");
        MostrarInOrden(raiz);

        Console.WriteLine("\nEn PreOrden");
        MostrarPreOrden(raiz);

        Console.WriteLine("\nEn PostOrden");
        MostrarPostOrden(raiz);
    }

    static Nodo Insertar(Nodo nodo, string nombre)
    {
        if(nodo == null)
        {
            return new Nodo(nombre);
        }
        
        if(string.Compare(nombre, nodo.Nombre, true) < 0)
        {
            nodo.Izquierdo = Insertar(nodo.Izquierdo, nombre);
        }
        else if(string.Compare(nombre, nodo.Nombre, true) > 0)
        {
            nodo.Derecho = Insertar(nodo.Derecho, nombre);
        }

        return nodo;
    }

    static void MostrarInOrden(Nodo nodo)
    {
        if(nodo != null)
        {
            MostrarInOrden(nodo.Izquierdo);
            Console.WriteLine(nodo.Nombre);
            MostrarInOrden(nodo.Derecho);
        }
    }

    static void MostrarPreOrden(Nodo nodo)
    {
        if (nodo != null)
        {
            Console.WriteLine(nodo.Nombre);
            MostrarInOrden(nodo.Izquierdo);
            MostrarInOrden(nodo.Derecho);
        }
    }

    static void MostrarPostOrden(Nodo nodo)
    {
        if (nodo != null)
        {
            MostrarInOrden(nodo.Izquierdo);
            MostrarInOrden(nodo.Derecho);
            Console.WriteLine(nodo.Nombre);
        }
    }
}