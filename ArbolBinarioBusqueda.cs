using System;

namespace ExamenUnidad4_ABB
{
    public class ArbolBinarioBusqueda
    {
        private NodoABB? raiz;

        public bool Insertar(int valor)
        {
            if (raiz == null)
            {
                raiz = new NodoABB(valor);
                return true;
            }
            return InsertarRecursivo(raiz, valor);
        }

        private bool InsertarRecursivo(NodoABB actual, int valor)
        {
            if (valor == actual.Valor)
            {
                return false; // No insertar duplicados
            }

            if (valor < actual.Valor)
            {
                if (actual.Izquierdo == null)
                {
                    actual.Izquierdo = new NodoABB(valor);
                    return true;
                }
                return InsertarRecursivo(actual.Izquierdo, valor);
            }
            else
            {
                if (actual.Derecho == null)
                {
                    actual.Derecho = new NodoABB(valor);
                    return true;
                }
                return InsertarRecursivo(actual.Derecho, valor);
            }
        }

        public bool Buscar(int valor)
        {
            return BuscarRecursivo(raiz, valor);
        }

        private bool BuscarRecursivo(NodoABB? actual, int valor)
        {
            if (actual == null)
                return false;

            if (valor == actual.Valor)
                return true;

            return valor < actual.Valor
                ? BuscarRecursivo(actual.Izquierdo, valor)
                : BuscarRecursivo(actual.Derecho, valor);
        }

        public void Recorrer(string tipo)
        {
            if (raiz == null)
            {
                Console.WriteLine("El árbol está vacío.");
                return;
            }

            switch (tipo.ToLower())
            {
                case "preorden":
                    Preorden(raiz);
                    break;
                case "inorden":
                    Inorden(raiz);
                    break;
                case "postorden":
                    Postorden(raiz);
                    break;
                default:
                    Console.WriteLine("Tipo de recorrido no válido.");
                    break;
            }
            Console.WriteLine();
        }

        private void Preorden(NodoABB? nodo)
        {
            if (nodo == null) return;
            Console.Write($"{nodo.Valor} ");
            Preorden(nodo.Izquierdo);
            Preorden(nodo.Derecho);
        }

        private void Inorden(NodoABB? nodo)
        {
            if (nodo == null) return;
            Inorden(nodo.Izquierdo);
            Console.Write($"{nodo.Valor} ");
            Inorden(nodo.Derecho);
        }

        private void Postorden(NodoABB? nodo)
        {
            if (nodo == null) return;
            Postorden(nodo.Izquierdo);
            Postorden(nodo.Derecho);
            Console.Write($"{nodo.Valor} ");
        }

        public int ContarNodos()
        {
            return ContarNodosRecursivo(raiz);
        }

        private int ContarNodosRecursivo(NodoABB? nodo)
        {
            if (nodo == null) return 0;
            return 1 + ContarNodosRecursivo(nodo.Izquierdo) + ContarNodosRecursivo(nodo.Derecho);
        }
    }
}