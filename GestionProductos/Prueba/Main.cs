using System;
// using System.Runtime.InteropServices;

namespace VentaProducto
{
    class Principal
    {
        public static void Main()
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("=== BIENVENIDO ===");
                Console.WriteLine("1 = Registrar compra");
                Console.WriteLine("2 = Mostrar compras");
                Console.WriteLine("3 = Salir");
                Console.Write("Introduzca su eleccion: ");
                opcion = Convert.ToInt32(Console.ReadLine());

                if (opcion == 1)
                {
                    Registrar.RegistrarProducto();
                    Proceso.CalcularTotal();
                    Console.WriteLine("\nRegistrado con exito");
                    Console.ReadKey();
                }
                else if (opcion == 2)
                {
                    Salida.MostrarVentas();
                    Console.Write("\nPresione ENTER para regresar... ");
                    Console.Clear();
                }
                else if (opcion == 3)
                {
                    Console.Clear();
                    Console.WriteLine("Salida del programa con exito");
                    break;
                }
                else
                {
                    Console.WriteLine("No disponemos de esta opcion");
                }
            } while (opcion != 3);
        }
    }
}