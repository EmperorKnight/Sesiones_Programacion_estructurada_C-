using System;
using System.Collections.Generic;

namespace VentaProducto
{
    public struct Producto
    {
        public string producto;
        public int cantidad;
        public double precio_unitario;
    }

    public static class Lista
    {
        public static List<Producto> listado = new List<Producto>();
    }

    public static class Registrar
    {
        public static void RegistrarProducto()
        {
            while (true)
            {
                Console.Clear();
                Producto nuevo_producto = new Producto();
                Console.Write("Escriba el nombre del producto: ");
                nuevo_producto.producto = Console.ReadLine();
                Console.Write("Ingrese la cantidad del producto a conprar: ");
                nuevo_producto.cantidad = Convert.ToInt32(Console.ReadLine());
                Console.Write("Ingrese el precio unitario del producto: ");
                nuevo_producto.precio_unitario = Convert.ToDouble(Console.ReadLine());
                Lista.listado.Add(nuevo_producto);

                Console.Write("Dejar de registrar productos? (si/no): ");
                string opcion = Console.ReadLine().ToLower().Trim();
                if (opcion == "si")
                {
                    break;
                }
            }
        }
    }
}
