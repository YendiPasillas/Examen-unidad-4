using System;
using System.Collections.Generic;

namespace ExamenUnidad4_Grafo
{
    public class GrafoNoDirigido
    {
        private readonly Dictionary<string, List<string>> adyacencia;

        public GrafoNoDirigido()
        {
            adyacencia = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        }

        public bool AgregarVertice(string vertice)
        {
            if (string.IsNullOrWhiteSpace(vertice))
                return false;

            vertice = vertice.Trim().ToUpper();
            if (adyacencia.ContainsKey(vertice))
                return false;

            adyacencia[vertice] = new List<string>();
            return true;
        }

        public bool AgregarArista(string origen, string destino, out string mensaje)
        {
            origen = origen.Trim().ToUpper();
            destino = destino.Trim().ToUpper();

            if (!adyacencia.ContainsKey(origen) || !adyacencia.ContainsKey(destino))
            {
                mensaje = "Uno o ambos vértices no existen en el grafo.";
                return false;
            }

            if (origen == destino)
            {
                mensaje = "No se permiten lazos simples (vértice hacia sí mismo) en esta operación.";
                return false;
            }

            if (!adyacencia[origen].Contains(destino))
                adyacencia[origen].Add(destino);

            if (!adyacencia[destino].Contains(origen))
                adyacencia[destino].Add(origen);

            mensaje = $"Arista ({origen} - {destino}) agregada correctamente.";
            return true;
        }

        public void MostrarVecinos(string vertice)
        {
            vertice = vertice.Trim().ToUpper();
            if (!adyacencia.ContainsKey(vertice))
            {
                Console.WriteLine($"El vértice '{vertice}' no existe.");
                return;
            }

            List<string> vecinos = adyacencia[vertice];
            if (vecinos.Count == 0)
            {
                Console.WriteLine($"El vértice '{vertice}' no tiene vecinos.");
            }
            else
            {
                Console.WriteLine($"Vecinos de '{vertice}': {string.Join(", ", vecinos)}");
            }
        }

        public void DFS(string inicio)
        {
            inicio = inicio.Trim().ToUpper();
            if (!adyacencia.ContainsKey(inicio))
            {
                Console.WriteLine($"El vértice '{inicio}' no existe.");
                return;
            }

            HashSet<string> visitados = new HashSet<string>();
            Console.Write($"DFS desde {inicio}: ");
            DFSRecursivo(inicio, visitados);
            Console.WriteLine();
        }

        private void DFSRecursivo(string actual, HashSet<string> visitados)
        {
            visitados.Add(actual);
            Console.Write($"{actual} ");

            foreach (string vecino in adyacencia[actual])
            {
                if (!visitados.Contains(vecino))
                {
                    DFSRecursivo(vecino, visitados);
                }
            }
        }

        public void BFS(string inicio)
        {
            inicio = inicio.Trim().ToUpper();
            if (!adyacencia.ContainsKey(inicio))
            {
                Console.WriteLine($"El vértice '{inicio}' no existe.");
                return;
            }

            HashSet<string> visitados = new HashSet<string>();
            Queue<string> cola = new Queue<string>();

            visitados.Add(inicio);
            cola.Enqueue(inicio);

            Console.Write($"BFS desde {inicio}: ");
            while (cola.Count > 0)
            {
                string actual = cola.Dequeue();
                Console.Write($"{actual} ");

                foreach (string vecino in adyacencia[actual])
                {
                    if (!visitados.Contains(vecino))
                    {
                        visitados.Add(vecino);
                        cola.Enqueue(vecino);
                    }
                }
            }
            Console.WriteLine();
        }
    }
}