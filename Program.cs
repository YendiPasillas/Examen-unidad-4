using System;

namespace ExamenUnidad4_Grafo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GrafoNoDirigido grafo = new GrafoNoDirigido();
            int opcion;

            do
            {
                Console.WriteLine("\n=== GRAFO NO DIRIGIDO (LISTAS DE ADYACENCIA) ===");
                Console.WriteLine("1. Agregar vértice");
                Console.WriteLine("2. Agregar arista");
                Console.WriteLine("3. Mostrar vecinos de un vértice");
                Console.WriteLine("4. Recorrido DFS (Profundidad)");
                Console.WriteLine("5. Recorrido BFS (Anchura)");
                Console.WriteLine("0. Salir");
                Console.Write("Selecciona una opción: ");

                while (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.Write("Entrada inválida. Ingresa un número entero: ");
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Nombre del vértice: ");
                        string? v = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(v) && grafo.AgregarVertice(v))
                            Console.WriteLine($"Vértice '{v.Trim().ToUpper()}' agregado.");
                        else
                            Console.WriteLine("No se pudo agregar (vacío o ya existente).");
                        break;

                    case 2:
                        Console.Write("Vértice origen: ");
                        string? origen = Console.ReadLine();
                        Console.Write("Vértice destino: ");
                        string? destino = Console.ReadLine();

                        if (!string.IsNullOrWhiteSpace(origen) && !string.IsNullOrWhiteSpace(destino))
                        {
                            grafo.AgregarArista(origen, destino, out string msg);
                            Console.WriteLine(msg);
                        }
                        else
                        {
                            Console.WriteLine("Debes ingresar ambos vértices.");
                        }
                        break;

                    case 3:
                        Console.Write("Vértice a consultar: ");
                        string? consultar = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(consultar))
                            grafo.MostrarVecinos(consultar);
                        else
                            Console.WriteLine("Entrada vacía.");
                        break;

                    case 4:
                        Console.Write("Vértice inicial para DFS: ");
                        string? inicioDfs = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(inicioDfs))
                            grafo.DFS(inicioDfs);
                        else
                            Console.WriteLine("Entrada vacía.");
                        break;

                    case 5:
                        Console.Write("Vértice inicial para BFS: ");
                        string? inicioBfs = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(inicioBfs))
                            grafo.BFS(inicioBfs);
                        else
                            Console.WriteLine("Entrada vacía.");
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