using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pilas_Colas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<int> pila_turnos = new Stack<int>();
            Queue<int> cola_turnos = new Queue<int>();
            int N;
            int ticket;

            Console.Write("Introduzca N tickets: ");
            while (!int.TryParse(Console.ReadLine(), out N))
            {
                Console.WriteLine("Debe introducir un numero entero. Intentelo de nuevo");
                Console.Write("\nIntroduzca N tickets: ");
            }

            for (int i = 0; i < N; i++)
            {
                Console.Write($"Introduzca el ticket #{i+1}: ");
                while (!int.TryParse(Console.ReadLine(), out ticket))
                {
                    Console.WriteLine("Debe introducir un numero entero. Intentelo de nuevo");
                    Console.Write($"Introduzca el ticket #{i+1}: ");
                }
                pila_turnos.Push(ticket);
            }

            cola_turnos = new Queue<int>(pila_turnos.Reverse());

            Console.WriteLine("\n----- Tickets del ultimo al primero (Pila inicial) -----\n");
            foreach (var i in pila_turnos)
            {
                Console.WriteLine($"Ticket {i}");
            }

            Console.WriteLine("\n----- Tiquets del primero al ultimo (Pila transformada en Cola) -----\n");
            foreach (var j in cola_turnos)
            {
                Console.WriteLine($"Ticket {j}");
            }

            Console.WriteLine("\n----- Orden de llegada (Pila resultante)-----\n");
            foreach (var k in pila_turnos)
            {
                Console.WriteLine($"Ticket {k}");
            }
        }
    }
}