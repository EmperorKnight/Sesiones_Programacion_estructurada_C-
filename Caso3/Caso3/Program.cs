using System;

public class Case3
{
    static void Main(string[] args)
    {
        int[] cantidad_productos = new int[5];
        double[] precios_unitarios = new double[5];
        double[] total = new double[5];

        Console.WriteLine("Introduzca la cantidad de cada producto a vender\n");
        int i = 0;
        while(i < cantidad_productos.Length)
        {
            Console.Write($"Producto #{i+1}: ");
            if (!int.TryParse(Console.ReadLine(), out int cantidad))
            {
                Console.WriteLine("\nDebe introducir un numero real. Intentelo de nuevo\n");
            }
            else
            {
                cantidad_productos[i] = cantidad;
                i++;
            }
        }

        Console.WriteLine("\nIntroduzca el precio unitario de cada producto\n");
        int j = 0;
        while (j < precios_unitarios.Length)
        {
            Console.Write($"Producto #{j+1}: ");
            if(!double.TryParse(Console.ReadLine(), out double precio_unitario))
            {
                Console.WriteLine("\nDebe introducir un numero real. Intentelo de nuevo\n");
            }
            else
            {
                precios_unitarios[j] = precio_unitario;
                j++;
            }
        }

        for (int k = 0; k < total.Length; k++)
        {
            total[k] = cantidad_productos[k] * precios_unitarios[k];
        }

        Console.Clear();
        Console.WriteLine("Viajes de cada semana y total general");

        Console.WriteLine("\n=== Factura ===");
        for (int l = 0; l < total.Length; l++)
        {
            Console.WriteLine($"\nVenta #{l+1}: ");
            Console.WriteLine($"Cantidad del producto #{l+1}: {cantidad_productos[l]}");
            Console.WriteLine($"Precio unitario del producto #{l+1}: C${precios_unitarios[l]:N2}");
            Console.WriteLine($"Valor Total: C${total[l]:N2}");
        }

        Console.WriteLine($"\nTotal general de ventas: C${total.Sum():N2}");

        Console.Write("\nPresione ENTER para salir del programa... ");
        Console.ReadKey();
        Console.Clear();
    }
}