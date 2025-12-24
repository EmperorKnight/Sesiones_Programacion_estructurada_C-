using System;

public class Caso1
{
    static void Main(string[] args)
    {
        int[] registro = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        int ID;

        do
        {
            Console.Write("\nIntroduzca su numero de identificacion: ");

            if (!int.TryParse(Console.ReadLine(), out ID))
            {
                Console.WriteLine("Debe introducir un numero entero. Intentelo de nuevo");
                Console.ReadKey();
                Console.Clear();
            }
            else if (!registro.Contains(ID))
            {
                Console.WriteLine("\nDebe introducir un numero ya registrado");
                Console.ReadKey();
                Console.Clear();
            }
            else
            {
                for (int i = 0; i < registro.Length; i++)
                {
                    if (registro[i] == ID)
                    {
                        Console.Write("\nQuiere modificarlo? (si/no): ");
                        string decision = Console.ReadLine().ToLower();

                        if (decision == "si")
                        {
                            Console.Write("\nIntroduzca el nuevo ID: ");
                            registro[i] = Convert.ToInt32(Console.ReadLine());
                            break;
                        }
                        else
                        {
                            Console.WriteLine("\nOk");
                            break;
                        }
                    }
                }

                Console.Write("\nContinuar modificando? (si/no): ");
                string opcion = Console.ReadLine().ToLower();
                if (opcion == "no")
                {
                    Console.WriteLine("\nOk");
                    break;
                }
            }

        } while (true);

        Console.WriteLine("\nLista de numeros de identificacion");
        foreach (int j in registro)
        {
            Console.Write(j + " ");
        }
        Console.WriteLine(" ");
        Console.ReadKey();
    }
}


//// Gestion de ventas de una tienda

//using System;

//public class Factura
//{
//    // Declaracion de variables

//    public static void Main()
//    {
//        string nombre = "";
//        int cantidad;
//        double precioUnitario;
//        double impuesto;
//        double subtotal;
//        double total;

//        EntradaDatos(ref nombre, out cantidad, out precioUnitario);
//        Calculos(cantidad, precioUnitario, out impuesto, out subtotal, out total);
//        ImpresionDatos(nombre, precioUnitario, cantidad, impuesto, subtotal, total);
//        Console.ReadKey();
//    }

//    public static void EntradaDatos(ref string nombre, out int cantidad, out double precioUnitario)
//    {
//        Console.Clear();
//        Console.Write("Escriba el nombre del producto: ");
//        nombre = Console.ReadLine();
//        Console.Write("Introduzca la cantidad de productos: ");
//        cantidad = Convert.ToInt32(Console.ReadLine());
//        Console.Write("Ingrese el precio unitario: ");
//        precioUnitario = Convert.ToDouble(Console.ReadLine());
//    }

//    public static void Calculos(int cantidad, double precioUnitario, out double impuesto, out double subtotal, out double total)
//    {
//        subtotal = cantidad * precioUnitario;
//        impuesto = subtotal * 0.15;
//        total = subtotal + impuesto;
//    }

//    public static void ImpresionDatos(string nombre, double precioUnitario, int cantidad, double impuesto, double subtotal, double total)
//    {
//        Console.Clear();
//        Console.WriteLine("\n***** Factura *****");
//        Console.WriteLine($"Nombre del producto: {nombre}");
//        Console.WriteLine($"Cantidad del producto: {cantidad}");
//        Console.WriteLine($"Precio del producto: {precioUnitario:N2}");
//        Console.WriteLine($"\nImpuesto: {impuesto:N2}");
//        Console.WriteLine($"Subtotal: {subtotal:N2}");
//        Console.WriteLine($"Total: {total:N2}");
//    }
}