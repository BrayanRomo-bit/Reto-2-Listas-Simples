namespace Reto_2_Listas_Simples
{
    partial class FrmRutaTesoro
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlEncabezado = new Panel();
            lblTotalNodos = new Label();
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            pnlFormulario = new Panel();
            btnVaciar = new Button();
            btnCargarEjemplo = new Button();
            btnLimpiar = new Button();
            btnEliminar = new Button();
            btnModificar = new Button();
            btnBuscar = new Button();
            btnInsertarFinal = new Button();
            btnInsertarInicio = new Button();
            nudPeligro = new NumericUpDown();
            lblPeligro = new Label();
            txtPista = new TextBox();
            lblPista = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            nudId = new NumericUpDown();
            lblId = new Label();
            lblSeccionDatos = new Label();
            pnlLista = new Panel();
            dgvRuta = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colUbicacion = new DataGridViewTextBoxColumn();
            colPista = new DataGridViewTextBoxColumn();
            colPeligro = new DataGridViewTextBoxColumn();
            lblTablaTitulo = new Label();
            pnlRecorrido = new Panel();
            txtRecorrido = new TextBox();
            lblRecorridoTitulo = new Label();
            pnlEncabezado.SuspendLayout();
            pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPeligro).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudId).BeginInit();
            pnlLista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRuta).BeginInit();
            pnlRecorrido.SuspendLayout();
            SuspendLayout();

            pnlEncabezado.BackColor = Color.FromArgb(27, 38, 59);
            pnlEncabezado.Controls.Add(lblTotalNodos);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(960, 68);
            pnlEncabezado.TabIndex = 0;

            lblTotalNodos.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalNodos.ForeColor = Color.White;
            lblTotalNodos.Location = new Point(740, 22);
            lblTotalNodos.Name = "lblTotalNodos";
            lblTotalNodos.Size = new Size(200, 24);
            lblTotalNodos.TabIndex = 2;
            lblTotalNodos.Text = "Nodos en ruta: 0";
            lblTotalNodos.TextAlign = ContentAlignment.MiddleRight;

            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = Color.FromArgb(224, 225, 221);
            lblSubtitulo.Location = new Point(22, 40);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(227, 15);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Simulador de Lista Simplemente Enlazada";

            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.FromArgb(233, 196, 106);
            lblTitulo.Location = new Point(20, 10);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(274, 30);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "La Ruta del Tesoro Perdido";

            pnlFormulario.BackColor = Color.White;
            pnlFormulario.BorderStyle = BorderStyle.FixedSingle;
            pnlFormulario.Controls.Add(btnVaciar);
            pnlFormulario.Controls.Add(btnCargarEjemplo);
            pnlFormulario.Controls.Add(btnLimpiar);
            pnlFormulario.Controls.Add(btnEliminar);
            pnlFormulario.Controls.Add(btnModificar);
            pnlFormulario.Controls.Add(btnBuscar);
            pnlFormulario.Controls.Add(btnInsertarFinal);
            pnlFormulario.Controls.Add(btnInsertarInicio);
            pnlFormulario.Controls.Add(nudPeligro);
            pnlFormulario.Controls.Add(lblPeligro);
            pnlFormulario.Controls.Add(txtPista);
            pnlFormulario.Controls.Add(lblPista);
            pnlFormulario.Controls.Add(txtNombre);
            pnlFormulario.Controls.Add(lblNombre);
            pnlFormulario.Controls.Add(nudId);
            pnlFormulario.Controls.Add(lblId);
            pnlFormulario.Controls.Add(lblSeccionDatos);
            pnlFormulario.Location = new Point(16, 82);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Size = new Size(324, 450);
            pnlFormulario.TabIndex = 1;

            btnVaciar.BackColor = Color.FromArgb(108, 117, 125);
            btnVaciar.Cursor = Cursors.Hand;
            btnVaciar.FlatAppearance.BorderSize = 0;
            btnVaciar.FlatStyle = FlatStyle.Flat;
            btnVaciar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVaciar.ForeColor = Color.White;
            btnVaciar.Location = new Point(166, 408);
            btnVaciar.Name = "btnVaciar";
            btnVaciar.Size = new Size(140, 32);
            btnVaciar.TabIndex = 16;
            btnVaciar.Text = "Vaciar Ruta";
            btnVaciar.UseVisualStyleBackColor = false;
            btnVaciar.Click += btnVaciar_Click;

            btnCargarEjemplo.BackColor = Color.FromArgb(42, 157, 143);
            btnCargarEjemplo.Cursor = Cursors.Hand;
            btnCargarEjemplo.FlatAppearance.BorderSize = 0;
            btnCargarEjemplo.FlatStyle = FlatStyle.Flat;
            btnCargarEjemplo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCargarEjemplo.ForeColor = Color.White;
            btnCargarEjemplo.Location = new Point(16, 408);
            btnCargarEjemplo.Name = "btnCargarEjemplo";
            btnCargarEjemplo.Size = new Size(140, 32);
            btnCargarEjemplo.TabIndex = 15;
            btnCargarEjemplo.Text = "Cargar Ejemplo";
            btnCargarEjemplo.UseVisualStyleBackColor = false;
            btnCargarEjemplo.Click += btnCargarEjemplo_Click;

            btnLimpiar.BackColor = Color.FromArgb(233, 236, 239);
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderColor = Color.FromArgb(206, 212, 218);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.FromArgb(33, 37, 41);
            btnLimpiar.Location = new Point(166, 370);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(140, 32);
            btnLimpiar.TabIndex = 14;
            btnLimpiar.Text = "Limpiar Campos";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;

            btnEliminar.BackColor = Color.FromArgb(231, 111, 81);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(16, 370);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(140, 32);
            btnEliminar.TabIndex = 13;
            btnEliminar.Text = "Eliminar por ID";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;

            btnModificar.BackColor = Color.FromArgb(244, 162, 97);
            btnModificar.Cursor = Cursors.Hand;
            btnModificar.FlatAppearance.BorderSize = 0;
            btnModificar.FlatStyle = FlatStyle.Flat;
            btnModificar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnModificar.ForeColor = Color.White;
            btnModificar.Location = new Point(166, 332);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(140, 32);
            btnModificar.TabIndex = 12;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;

            btnBuscar.BackColor = Color.FromArgb(65, 90, 119);
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(16, 332);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(140, 32);
            btnBuscar.TabIndex = 11;
            btnBuscar.Text = "Buscar por ID";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;

            btnInsertarFinal.BackColor = Color.FromArgb(27, 38, 59);
            btnInsertarFinal.Cursor = Cursors.Hand;
            btnInsertarFinal.FlatAppearance.BorderSize = 0;
            btnInsertarFinal.FlatStyle = FlatStyle.Flat;
            btnInsertarFinal.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInsertarFinal.ForeColor = Color.White;
            btnInsertarFinal.Location = new Point(166, 294);
            btnInsertarFinal.Name = "btnInsertarFinal";
            btnInsertarFinal.Size = new Size(140, 32);
            btnInsertarFinal.TabIndex = 10;
            btnInsertarFinal.Text = "Insertar Final";
            btnInsertarFinal.UseVisualStyleBackColor = false;
            btnInsertarFinal.Click += btnInsertarFinal_Click;

            btnInsertarInicio.BackColor = Color.FromArgb(13, 110, 253);
            btnInsertarInicio.Cursor = Cursors.Hand;
            btnInsertarInicio.FlatAppearance.BorderSize = 0;
            btnInsertarInicio.FlatStyle = FlatStyle.Flat;
            btnInsertarInicio.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInsertarInicio.ForeColor = Color.White;
            btnInsertarInicio.Location = new Point(16, 294);
            btnInsertarInicio.Name = "btnInsertarInicio";
            btnInsertarInicio.Size = new Size(140, 32);
            btnInsertarInicio.TabIndex = 9;
            btnInsertarInicio.Text = "Insertar Inicio";
            btnInsertarInicio.UseVisualStyleBackColor = false;
            btnInsertarInicio.Click += btnInsertarInicio_Click;

            nudPeligro.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudPeligro.Location = new Point(16, 256);
            nudPeligro.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudPeligro.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudPeligro.Name = "nudPeligro";
            nudPeligro.Size = new Size(290, 24);
            nudPeligro.TabIndex = 8;
            nudPeligro.Value = new decimal(new int[] { 1, 0, 0, 0 });

            lblPeligro.AutoSize = true;
            lblPeligro.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPeligro.ForeColor = Color.FromArgb(52, 58, 64);
            lblPeligro.Location = new Point(16, 236);
            lblPeligro.Name = "lblPeligro";
            lblPeligro.Size = new Size(131, 15);
            lblPeligro.TabIndex = 7;
            lblPeligro.Text = "Nivel de peligro (1 - 10):";

            txtPista.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPista.Location = new Point(16, 174);
            txtPista.MaxLength = 200;
            txtPista.Multiline = true;
            txtPista.Name = "txtPista";
            txtPista.ScrollBars = ScrollBars.Vertical;
            txtPista.Size = new Size(290, 54);
            txtPista.TabIndex = 6;

            lblPista.AutoSize = true;
            lblPista.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPista.ForeColor = Color.FromArgb(52, 58, 64);
            lblPista.Location = new Point(16, 154);
            lblPista.Name = "lblPista";
            lblPista.Size = new Size(34, 15);
            lblPista.TabIndex = 5;
            lblPista.Text = "Pista:";

            txtNombre.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNombre.Location = new Point(16, 120);
            txtNombre.MaxLength = 80;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(290, 24);
            txtNombre.TabIndex = 4;

            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNombre.ForeColor = Color.FromArgb(52, 58, 64);
            lblNombre.Location = new Point(16, 100);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(125, 15);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "Nombre de ubicación:";

            nudId.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nudId.Location = new Point(16, 66);
            nudId.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudId.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudId.Name = "nudId";
            nudId.Size = new Size(290, 24);
            nudId.TabIndex = 2;
            nudId.Value = new decimal(new int[] { 1, 0, 0, 0 });

            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblId.ForeColor = Color.FromArgb(52, 58, 64);
            lblId.Location = new Point(16, 46);
            lblId.Name = "lblId";
            lblId.Size = new Size(92, 15);
            lblId.TabIndex = 1;
            lblId.Text = "ID de ubicación:";

            lblSeccionDatos.AutoSize = true;
            lblSeccionDatos.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSeccionDatos.ForeColor = Color.FromArgb(27, 38, 59);
            lblSeccionDatos.Location = new Point(16, 14);
            lblSeccionDatos.Name = "lblSeccionDatos";
            lblSeccionDatos.Size = new Size(161, 20);
            lblSeccionDatos.TabIndex = 0;
            lblSeccionDatos.Text = "Datos de la Ubicación";

            pnlLista.BackColor = Color.White;
            pnlLista.BorderStyle = BorderStyle.FixedSingle;
            pnlLista.Controls.Add(dgvRuta);
            pnlLista.Controls.Add(lblTablaTitulo);
            pnlLista.Location = new Point(354, 82);
            pnlLista.Name = "pnlLista";
            pnlLista.Size = new Size(590, 450);
            pnlLista.TabIndex = 2;

            dgvRuta.AllowUserToAddRows = false;
            dgvRuta.AllowUserToDeleteRows = false;
            dgvRuta.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 249, 250);
            dgvRuta.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvRuta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRuta.BackgroundColor = Color.White;
            dgvRuta.BorderStyle = BorderStyle.FixedSingle;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(27, 38, 59);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(27, 38, 59);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvRuta.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvRuta.ColumnHeadersHeight = 32;
            dgvRuta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRuta.Columns.AddRange(new DataGridViewColumn[] { colId, colUbicacion, colPista, colPeligro });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(27, 38, 59);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvRuta.DefaultCellStyle = dataGridViewCellStyle3;
            dgvRuta.EnableHeadersVisualStyles = false;
            dgvRuta.GridColor = Color.FromArgb(222, 226, 230);
            dgvRuta.Location = new Point(14, 44);
            dgvRuta.MultiSelect = false;
            dgvRuta.Name = "dgvRuta";
            dgvRuta.ReadOnly = true;
            dgvRuta.RowHeadersVisible = false;
            dgvRuta.RowTemplate.Height = 28;
            dgvRuta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRuta.Size = new Size(560, 392);
            dgvRuta.TabIndex = 1;
            dgvRuta.CellClick += dgvRuta_CellClick;

            colId.FillWeight = 14F;
            colId.HeaderText = "ID";
            colId.Name = "colId";
            colId.ReadOnly = true;

            colUbicacion.FillWeight = 32F;
            colUbicacion.HeaderText = "Ubicación";
            colUbicacion.Name = "colUbicacion";
            colUbicacion.ReadOnly = true;

            colPista.FillWeight = 38F;
            colPista.HeaderText = "Pista";
            colPista.Name = "colPista";
            colPista.ReadOnly = true;

            colPeligro.FillWeight = 16F;
            colPeligro.HeaderText = "Peligro";
            colPeligro.Name = "colPeligro";
            colPeligro.ReadOnly = true;

            lblTablaTitulo.AutoSize = true;
            lblTablaTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTablaTitulo.ForeColor = Color.FromArgb(27, 38, 59);
            lblTablaTitulo.Location = new Point(14, 14);
            lblTablaTitulo.Name = "lblTablaTitulo";
            lblTablaTitulo.Size = new Size(242, 20);
            lblTablaTitulo.TabIndex = 0;
            lblTablaTitulo.Text = "Ubicaciones en la Lista Enlazada";

            pnlRecorrido.BackColor = Color.White;
            pnlRecorrido.BorderStyle = BorderStyle.FixedSingle;
            pnlRecorrido.Controls.Add(txtRecorrido);
            pnlRecorrido.Controls.Add(lblRecorridoTitulo);
            pnlRecorrido.Location = new Point(16, 544);
            pnlRecorrido.Name = "pnlRecorrido";
            pnlRecorrido.Size = new Size(928, 78);
            pnlRecorrido.TabIndex = 3;

            txtRecorrido.BackColor = Color.FromArgb(248, 249, 250);
            txtRecorrido.BorderStyle = BorderStyle.FixedSingle;
            txtRecorrido.Font = new Font("Consolas", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRecorrido.ForeColor = Color.FromArgb(27, 38, 59);
            txtRecorrido.Location = new Point(14, 30);
            txtRecorrido.Multiline = true;
            txtRecorrido.Name = "txtRecorrido";
            txtRecorrido.ReadOnly = true;
            txtRecorrido.ScrollBars = ScrollBars.Horizontal;
            txtRecorrido.Size = new Size(898, 36);
            txtRecorrido.TabIndex = 1;
            txtRecorrido.Text = "Inicio -> NULL";
            txtRecorrido.WordWrap = false;

            lblRecorridoTitulo.AutoSize = true;
            lblRecorridoTitulo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecorridoTitulo.ForeColor = Color.FromArgb(27, 38, 59);
            lblRecorridoTitulo.Location = new Point(14, 8);
            lblRecorridoTitulo.Name = "lblRecorridoTitulo";
            lblRecorridoTitulo.Size = new Size(227, 17);
            lblRecorridoTitulo.TabIndex = 0;
            lblRecorridoTitulo.Text = "Recorrido de la Lista (Inicio → NULL):";

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(960, 636);
            Controls.Add(pnlRecorrido);
            Controls.Add(pnlLista);
            Controls.Add(pnlFormulario);
            Controls.Add(pnlEncabezado);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmRutaTesoro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reto 2 - La Ruta del Tesoro Perdido";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPeligro).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudId).EndInit();
            pnlLista.ResumeLayout(false);
            pnlLista.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRuta).EndInit();
            pnlRecorrido.ResumeLayout(false);
            pnlRecorrido.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblTotalNodos;
        private Panel pnlFormulario;
        private Label lblSeccionDatos;
        private Label lblId;
        private NumericUpDown nudId;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblPista;
        private TextBox txtPista;
        private Label lblPeligro;
        private NumericUpDown nudPeligro;
        private Button btnInsertarInicio;
        private Button btnInsertarFinal;
        private Button btnBuscar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private Button btnCargarEjemplo;
        private Button btnVaciar;
        private Panel pnlLista;
        private Label lblTablaTitulo;
        private DataGridView dgvRuta;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colUbicacion;
        private DataGridViewTextBoxColumn colPista;
        private DataGridViewTextBoxColumn colPeligro;
        private Panel pnlRecorrido;
        private Label lblRecorridoTitulo;
        private TextBox txtRecorrido;
    }
}
