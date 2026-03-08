
using System;
using System.Collections.Generic;

class Biblioteca
{
    static void Main()
    {
        HashSet<string> codigos = new HashSet<string>();
        Dictionary<string, string> libros = new Dictionary<string, string>();

        int opcion = 0;

        do
        {
            Console.WriteLine("\n--- SISTEMA DE BIBLIOTECA ---");
            Console.WriteLine("1. Registrar libro");
            Console.WriteLine("2. Consultar libro");
            Console.WriteLine("3. Ver todos los libros");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");

            int.TryParse(Console.ReadLine(), out opcion);

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese código del libro: ");
                    string codigo = Console.ReadLine();

                    if (codigos.Contains(codigo))
                    {
                        Console.WriteLine("El libro ya está registrado.");
                    }
                    else
                    {
                        Console.Write("Ingrese título del libro: ");
                        string titulo = Console.ReadLine();

                        codigos.Add(codigo);
                        libros.Add(codigo, titulo);

                        Console.WriteLine("Libro registrado correctamente.");
                    }
                    break;

                case 2:
                    Console.Write("Ingrese código del libro: ");
                    string buscar = Console.ReadLine();

                    if (libros.ContainsKey(buscar))
                    {
                        Console.WriteLine("Título: " + libros[buscar]);
                    }
                    else
                    {
                        Console.WriteLine("Libro no encontrado.");
                    }
                    break;

                case 3:
                    Console.WriteLine("\nLista de libros:");
                    foreach (var libro in libros)
                    {
                        Console.WriteLine(libro.Key + " - " + libro.Value);
                    }
                    break;
            }

        } while (opcion != 4);
    }
}
