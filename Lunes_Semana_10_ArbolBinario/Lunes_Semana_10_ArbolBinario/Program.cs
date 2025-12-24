using System;

public class Arbol_Binario
{
    static void Main(string[] args)
    {
        // Arboles binarios con programacion estructurada
        int[] numeros = { 6, 17, 13, 33, 48, 42, 27 };

        Console.WriteLine("Lista de numeros en PostOrden");
        for(int i = 0; i < numeros.Length; i++)
        {
            Console.WriteLine(numeros[i] + " ");
        }

        // Ordenamiento de numeros en inorden (EntreOrden)
        Array.Sort(numeros);

        Console.WriteLine("\nLista de numeros en EntreOrden");
        for(int i = 0; i < numeros.Length; i++)
        {
            Console.WriteLine(numeros[i] + " ");
        }
    }
}