using System;

namespace VentaProducto
{
    public class Salida
    {
        public static void MostrarVentas()
        {
            int cantidad = Lista.listado.Count;
            int i = 0;
            Console.Clear();
            if (cantidad == 0)
            {
                Console.WriteLine("=== No hay ventas realizadas con anterioridad ===");
                Console.ReadKey();
            }
            else
            {
                foreach (var p in Lista.listado)
                {
                    Console.WriteLine($"Compra #{i + 1}");
                    Console.WriteLine($"Producto: {p.producto}");
                    Console.WriteLine($"Cantidad: {p.cantidad:N2}");
                    Console.WriteLine($"Precio Unitario: C${p.precio_unitario:N2}");
                    Console.WriteLine($"Total de la venta: C${Lista2.Listado[i]}");
                    Console.WriteLine(" ");
                    i++;
                }
                Console.ReadKey();
            }
        }
    }
}
