using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Procesamiento de Nombres de Usuario\n");
        Console.Write("Ingrese su nombre completo: ");
        string nombreCompleto = Console.ReadLine();

        Console.WriteLine($"\n1. Longitud del nombre: {nombreCompleto.Length}");
        Console.WriteLine($"2. En mayúsculas: {nombreCompleto.ToUpper()}");
        Console.WriteLine($"3. En minúsculas: {nombreCompleto.ToLower()}");
        Console.WriteLine($"4. Sin espacios al inicio o final: {nombreCompleto.Trim()}");
        Console.WriteLine($"5. Contiene la palabra 'Lopez'? {nombreCompleto.Contains("Lopez")}");
        Console.WriteLine($"6. ¿Empieza con 'Juan'? {nombreCompleto.StartsWith("Juan")}");
        Console.WriteLine($"7. ¿Termina con 'Martinez'? {nombreCompleto.EndsWith("Martinez")}");
        Console.WriteLine($"8. Primer nombre: {nombreCompleto.Substring(0, nombreCompleto.IndexOf(" "))}");
        Console.WriteLine($"9. Posición del primer espacio: {nombreCompleto.IndexOf(" ")}");
        Console.WriteLine($"10. Reemplazando espacios por guiones bajos: {nombreCompleto.Replace(" ", "_")}");

        Console.WriteLine("11. Partes del nombre:");
        string[] partes = nombreCompleto.Split(' ');
        foreach (string p in partes)
        {
            Console.WriteLine($"   - {p}");
        }

        Console.WriteLine($"12. Nombre unido con guiones: {string.Join("-", partes)}");
        string primerNombre = nombreCompleto.Substring(0, nombreCompleto.IndexOf(" "));
        Console.WriteLine($"13. Usuario sugerido: {primerNombre.Insert(primerNombre.Length, "123")}");
        Console.WriteLine($"14. Cadena sin el primer nombre: {nombreCompleto.Remove(0, primerNombre.Length).Trim()}");

        int comparacion = string.Compare(primerNombre, "Carlos", true);
        Console.WriteLine($"15. Comparación con 'Carlos': {(string.Compare(primerNombre, "Carlos", true) == 0 ? "Iguales" : "Diferentes")}");
    }
}
