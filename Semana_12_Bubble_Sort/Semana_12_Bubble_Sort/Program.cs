using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortPractice
{
    internal class Program
    {
        public static void Main()
        {
            int n = 10;
            int[] datos = new int[n];

            Console.WriteLine("Algoritmo Bubble Sort (Burbuja)");
            //Crear objeto aleatorios a partir de la clase Ramdom
            Random aleatorios = new Random();


            //llenar arreglo
            for (int i = 0; i < n; i++)
                datos[i] = aleatorios.Next(0, 10000);

            //Ordenar arreglo

            bool cambio;
            var inicio = DateTime.Now;
            for (int i = 0; i < n - 1; i++)
            {
                cambio = false;
                for (int j = 0; j < n - 1 - i; j++)
                {

                    if (datos[j] < datos[j + 1])
                    {
                        int temp = datos[j];
                        datos[j] = datos[j + 1];
                        datos[j + 1] = temp;
                        cambio = true;

                    }

                }
                if (!cambio)
                    break;
            }
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine(datos[i]);
            }

            var fin = DateTime.Now;
            var tiempo = fin - inicio;

            Console.WriteLine($"Tamaño de la entrada/talla es: {n}");
            Console.WriteLine($"Tiempo de ejecución real del ordenamiento es: ({tiempo.TotalMilliseconds}) milisegundos");
            Console.WriteLine($"Tiempo de ejecución real del ordenamiento es: ({tiempo.TotalSeconds}) segundos");
            Console.ReadLine();
        }
    }
}
