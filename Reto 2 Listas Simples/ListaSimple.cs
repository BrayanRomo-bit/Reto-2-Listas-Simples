using System.Text;

namespace Reto_2_Listas_Simples
{
    public class ListaSimple
    {
        public Nodo? Inicio { get; private set; }

        public ListaSimple()
        {
            Inicio = null;
        }

        public bool EstaVacia()
        {
            return Inicio == null;
        }

        public bool ExisteId(int id)
        {
            Nodo? actual = Inicio;
            while (actual != null)
            {
                if (actual.Id == id)
                {
                    return true;
                }
                actual = actual.Siguiente;
            }
            return false;
        }

        public bool InsertarInicio(int id, string nombre, string pista, int nivelPeligro)
        {
            if (ExisteId(id))
            {
                return false;
            }

            Nodo nuevo = new Nodo(id, nombre, pista, nivelPeligro);
            nuevo.Siguiente = Inicio;
            Inicio = nuevo;
            return true;
        }

        public bool InsertarFinal(int id, string nombre, string pista, int nivelPeligro)
        {
            if (ExisteId(id))
            {
                return false;
            }

            Nodo nuevo = new Nodo(id, nombre, pista, nivelPeligro);
            if (Inicio == null)
            {
                Inicio = nuevo;
                return true;
            }

            Nodo actual = Inicio;
            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }
            actual.Siguiente = nuevo;
            return true;
        }

        public int Contar()
        {
            int contador = 0;
            Nodo? actual = Inicio;
            while (actual != null)
            {
                contador++;
                actual = actual.Siguiente;
            }
            return contador;
        }

        public string ObtenerRecorridoTexto()
        {
            if (Inicio == null)
            {
                return "Inicio -> NULL";
            }

            StringBuilder sb = new StringBuilder();
            sb.Append("Inicio -> ");
            Nodo? actual = Inicio;
            while (actual != null)
            {
                sb.Append("[");
                sb.Append(actual.Id);
                sb.Append(": ");
                sb.Append(actual.Nombre);
                sb.Append("] -> ");
                actual = actual.Siguiente;
            }
            sb.Append("NULL");
            return sb.ToString();
        }
    }
}
