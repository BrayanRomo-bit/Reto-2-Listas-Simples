namespace Reto_2_Listas_Simples
{
    public partial class FrmRutaTesoro : Form
    {
        private readonly ListaSimple listaRuta = new ListaSimple();

        public FrmRutaTesoro()
        {
            InitializeComponent();
            ActualizarVista();
        }

        private void ActualizarVista()
        {
            dgvRuta.Rows.Clear();
            Nodo? actual = listaRuta.Inicio;
            while (actual != null)
            {
                dgvRuta.Rows.Add(actual.Id, actual.Nombre, actual.Pista, actual.NivelPeligro);
                actual = actual.Siguiente;
            }
            txtRecorrido.Text = listaRuta.ObtenerRecorridoTexto();
            lblTotalNodos.Text = $"Nodos en ruta: {listaRuta.Contar()}";
        }

        private bool ValidarCamposEntrada(out int id, out string nombre, out string pista, out int peligro)
        {
            id = (int)nudId.Value;
            nombre = txtNombre.Text.Trim();
            pista = txtPista.Text.Trim();
            peligro = (int)nudPeligro.Value;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("Ingresa el nombre de la ubicación.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(pista))
            {
                MessageBox.Show("Ingresa la pista de la ubicación.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPista.Focus();
                return false;
            }

            return true;
        }

        private void LimpiarCampos()
        {
            nudId.Value = 1;
            txtNombre.Clear();
            txtPista.Clear();
            nudPeligro.Value = 1;
            nudId.Focus();
        }

        private void btnInsertarInicio_Click(object? sender, EventArgs e)
        {
            if (!ValidarCamposEntrada(out int id, out string nombre, out string pista, out int peligro))
            {
                return;
            }

            if (!listaRuta.InsertarInicio(id, nombre, pista, peligro))
            {
                MessageBox.Show($"Ya existe una ubicación con el ID {id}.", "ID duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ActualizarVista();
            LimpiarCampos();
        }

        private void btnInsertarFinal_Click(object? sender, EventArgs e)
        {
            if (!ValidarCamposEntrada(out int id, out string nombre, out string pista, out int peligro))
            {
                return;
            }

            if (!listaRuta.InsertarFinal(id, nombre, pista, peligro))
            {
                MessageBox.Show($"Ya existe una ubicación con el ID {id}.", "ID duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ActualizarVista();
            LimpiarCampos();
        }

        private void btnBuscar_Click(object? sender, EventArgs e)
        {
            int id = (int)nudId.Value;
            Nodo? nodo = listaRuta.Buscar(id);
            if (nodo == null)
            {
                MessageBox.Show($"No se encontró ninguna ubicación con el ID {id}.", "Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            txtNombre.Text = nodo.Nombre;
            txtPista.Text = nodo.Pista;
            nudPeligro.Value = nodo.NivelPeligro;
            SeleccionarFilaPorId(id);
            MessageBox.Show($"Ubicación encontrada:\nNombre: {nodo.Nombre}\nPista: {nodo.Pista}\nNivel de peligro: {nodo.NivelPeligro}", "Resultado de búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnModificar_Click(object? sender, EventArgs e)
        {
            if (!ValidarCamposEntrada(out int id, out string nombre, out string pista, out int peligro))
            {
                return;
            }

            if (!listaRuta.Modificar(id, nombre, pista, peligro))
            {
                MessageBox.Show($"No existe una ubicación con el ID {id} para modificar.", "Modificar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ActualizarVista();
            SeleccionarFilaPorId(id);
            MessageBox.Show($"Ubicación con ID {id} modificada correctamente.", "Modificar", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            int id = (int)nudId.Value;
            if (!listaRuta.Eliminar(id))
            {
                MessageBox.Show($"No se encontró ninguna ubicación con el ID {id} para eliminar.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ActualizarVista();
            LimpiarCampos();
            MessageBox.Show($"Ubicación con ID {id} eliminada de la ruta.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnCargarEjemplo_Click(object? sender, EventArgs e)
        {
            listaRuta.Vaciar();
            listaRuta.InsertarFinal(1, "Playa del Naufragio", "Busca bajo la palmera inclinada al norte", 5);
            listaRuta.InsertarFinal(2, "Cueva del Kraken", "Sigue el eco de las olas en la roca negra", 9);
            listaRuta.InsertarFinal(3, "Isla Calavera", "Cuenta diez pasos desde la estatua de piedra", 7);
            listaRuta.InsertarFinal(4, "Templo Perdido", "El cofre descansa detrás del altar dorado", 8);
            ActualizarVista();
            LimpiarCampos();
        }

        private void btnVaciar_Click(object? sender, EventArgs e)
        {
            if (listaRuta.EstaVacia())
            {
                MessageBox.Show("La ruta ya se encuentra vacía.", "Vaciar ruta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirmacion = MessageBox.Show("¿Deseas eliminar todas las ubicaciones de la ruta?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmacion == DialogResult.Yes)
            {
                listaRuta.Vaciar();
                ActualizarVista();
                LimpiarCampos();
            }
        }

        private void dgvRuta_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            object? valorId = dgvRuta.Rows[e.RowIndex].Cells[0].Value;
            if (valorId != null && int.TryParse(valorId.ToString(), out int id))
            {
                Nodo? nodo = listaRuta.Buscar(id);
                if (nodo != null)
                {
                    nudId.Value = nodo.Id;
                    txtNombre.Text = nodo.Nombre;
                    txtPista.Text = nodo.Pista;
                    nudPeligro.Value = nodo.NivelPeligro;
                }
            }
        }

        private void SeleccionarFilaPorId(int id)
        {
            dgvRuta.ClearSelection();
            foreach (DataGridViewRow fila in dgvRuta.Rows)
            {
                object? valor = fila.Cells[0].Value;
                if (valor != null && int.TryParse(valor.ToString(), out int filaId) && filaId == id)
                {
                    fila.Selected = true;
                    break;
                }
            }
        }
    }
}
