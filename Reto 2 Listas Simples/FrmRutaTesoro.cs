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
        }

        private void btnModificar_Click(object? sender, EventArgs e)
        {
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnCargarEjemplo_Click(object? sender, EventArgs e)
        {
        }

        private void btnVaciar_Click(object? sender, EventArgs e)
        {
        }

        private void dgvRuta_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
