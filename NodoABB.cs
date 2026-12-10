namespace ExamenUnidad4_ABB
{
    public class NodoABB
    {
        public int Valor;
        public NodoABB? Izquierdo;
        public NodoABB? Derecho;

        public NodoABB(int valor)
        {
            Valor = valor;
            Izquierdo = null;
            Derecho = null;
        }
    }
}
