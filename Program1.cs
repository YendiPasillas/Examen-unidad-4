using System;

namespace ExamenUnidad4_ABB
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArbolBinarioBusqueda arbol = new ArbolBinarioBusqueda();
            int opcion;

            do
            {
                Console.WriteLine("\n=== ÁRBOL BINARIO DE BÚSQUEDA (ABB) ===");
                Console.WriteLine("1. Insertar número entero");
                Console.WriteLine("2. Buscar valor");
                Console.WriteLine("3. Mostrar recorridos (Preorden, Inorden, Postorden)");
                Console.WriteLine("4. Mostrar total de nodos");
                Console.WriteLine("0. Salir");
                Console.Write("Selecciona una opción: ");

                while (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.Write("Entrada inválida. Ingresa un número entero: ");
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingresa el número entero a insertar: ");
                        if (int.TryParse(Console.ReadLine(), out int numInsertar))
                        {
                            if (arbol.Insertar(numInsertar))
                                Console.WriteLine($"Valor {numInsertar} insertado correctamente.");
                            else
                                Console.WriteLine($"El valor {numInsertar} ya existe; no se permiten duplicados.");
                        }
                        else
                        {
                            Console.WriteLine("Error: debes ingresar un número entero válido.");
                        }
                        break;

                    case 2:
                        Console.Write("Ingresa el valor a buscar: ");
                        if (int.TryParse(Console.ReadLine(), out int numBuscar))
                        {
                            bool existe = arbol.Buscar(numBuscar);
                            Console.WriteLine(existe
                                ? $"El valor {numBuscar} SÍ existe en el árbol."
                                : $"El valor {numBuscar} NO existe en el árbol.");
                        }
                        else
                        {
                            Console.WriteLine("Error: debes ingresar un número entero válido.");
                        }
                        break;

                    case 3:
                        Console.Write("Preorden:  ");
                        arbol.Recorrer("preorden");
                        Console.Write("Inorden:   ");
                        arbol.Recorrer("inorden");
                        Console.Write("Postorden: ");
                        arbol.Recorrer("postorden");
                        break;

                    case 4:
                        Console.WriteLine($"Total de nodos en el árbol: {arbol.ContarNodos()}");
                        break;

                    case 0:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

            } while (opcion != 0);
        }
    }
}
