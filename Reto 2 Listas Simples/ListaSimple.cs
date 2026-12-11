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

        public Nodo? Buscar(int id)
        {
            Nodo? actual = Inicio;
            while (actual != null)
            {
                if (actual.Id == id)
                {
                    return actual;
                }
                actual = actual.Siguiente;
            }
            return null;
        }

        public bool Modificar(int id, string nuevoNombre, string nuevaPista, int nuevoNivelPeligro)
        {
            Nodo? encontrado = Buscar(id);
            if (encontrado == null)
            {
                return false;
            }

            encontrado.Nombre = nuevoNombre;
            encontrado.Pista = nuevaPista;
            encontrado.NivelPeligro = nuevoNivelPeligro;
            return true;
        }

        public bool Eliminar(int id)
        {
            if (Inicio == null)
            {
                return false;
            }

            if (Inicio.Id == id)
            {
                Inicio = Inicio.Siguiente;
                return true;
            }

            Nodo anterior = Inicio;
            Nodo? actual = Inicio.Siguiente;
            while (actual != null)
            {
                if (actual.Id == id)
                {
                    anterior.Siguiente = actual.Siguiente;
                    return true;
                }
                anterior = actual;
                actual = actual.Siguiente;
            }

            return false;
        }

        public void Vaciar()
        {
            Inicio = null;
        }
    }
}
