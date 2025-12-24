using System;

namespace VentaProducto
{
    public class Lista2
    {
        public static List<double> Listado = new List<double>();
    }

    public class Proceso
    {
        public static void CalcularTotal()
        {
            foreach (var c in Lista.listado)
            {
                double total = c.cantidad * c.precio_unitario;
                Lista2.Listado.Add(total);
            }
        }
    }
}
