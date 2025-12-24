//Ejemplo

using System;

public class Arreglo_Bidimenionales_Lunes
{
    static void Main(string[] args)
    {
        int[,] matriz = new int[3,3];

        for(int i = 0; i <= 2; i++)
        {
            for(int j = 0; j <= 2; j++)
            {
                matriz[i, j] = i + j;
            }
        }

        for (int i = 0; i <= 2; i++)
        {
            for (int j = 0; j <= 2; j++)
            {
                Console.Write(matriz[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }
}