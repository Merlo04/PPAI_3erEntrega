namespace PPAI2025DiseñoMasivo
{
    partial class PantallaRegistrarResultadoDeRevisionManual
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbl_eventosPtesRevision = new Label();
            dgvEventosPendientes = new DataGridView();
            c_fechaOcurrencia = new DataGridViewTextBoxColumn();
            c_latitudEpicentro = new DataGridViewTextBoxColumn();
            c_latitud = new DataGridViewTextBoxColumn();
            c_LongitudEpicentro = new DataGridViewTextBoxColumn();
            c_longitudHipocentro = new DataGridViewTextBoxColumn();
            c_Magnitud = new DataGridViewTextBoxColumn();
            c_estado = new DataGridViewTextBoxColumn();
            btn_revisar = new Button();
            btn_Cancelar = new Button();
            lblEventoSeleccionado = new Label();
            dgvEventoSeleccionado = new DataGridView();
            btnModificarAlcance = new Button();
            gbox_DatosAModificar = new GroupBox();
            txtbox_Origen = new TextBox();
            txtbox_Alcance = new TextBox();
            txtbox_Magnitud = new TextBox();
            lblOrigen = new Label();
            lblMagnitud = new Label();
            lblAlcance = new Label();
            btnModificarOrigen = new Button();
            btnModificarMagnitud = new Button();
            btn_VisualizarMapa = new Button();
            btn_Confirmar = new Button();
            cmb_Acciones = new ComboBox();
            lbl_acciones = new Label();
            lbl_Alcance = new Label();
            lbl_Clasificacion = new Label();
            lbl_Origen = new Label();
            lbl_Estado = new Label();
            btnRechazar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEventosPendientes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEventoSeleccionado).BeginInit();
            gbox_DatosAModificar.SuspendLayout();
            SuspendLayout();
            // 
            // lbl_eventosPtesRevision
            // 
            lbl_eventosPtesRevision.AutoSize = true;
            lbl_eventosPtesRevision.Location = new Point(48, 32);
            lbl_eventosPtesRevision.Name = "lbl_eventosPtesRevision";
            lbl_eventosPtesRevision.Size = new Size(169, 15);
            lbl_eventosPtesRevision.TabIndex = 0;
            lbl_eventosPtesRevision.Text = "Eventos pendientes de revision";
            // 
            // dgvEventosPendientes
            // 
            dgvEventosPendientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEventosPendientes.Columns.AddRange(new DataGridViewColumn[] { c_fechaOcurrencia, c_latitudEpicentro, c_latitud, c_LongitudEpicentro, c_longitudHipocentro, c_Magnitud, c_estado });
            dgvEventosPendientes.Location = new Point(48, 62);
            dgvEventosPendientes.Name = "dgvEventosPendientes";
            dgvEventosPendientes.RowTemplate.Height = 25;
            dgvEventosPendientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEventosPendientes.Size = new Size(861, 268);
            dgvEventosPendientes.TabIndex = 1;
            dgvEventosPendientes.CellContentClick += dgvEventosPendientes_CellContentClick;
            // 
            // c_fechaOcurrencia
            // 
            c_fechaOcurrencia.HeaderText = "Fecha Ocurrencia";
            c_fechaOcurrencia.Name = "c_fechaOcurrencia";
            // 
            // c_latitudEpicentro
            // 
            c_latitudEpicentro.HeaderText = "Latitud Epicentro";
            c_latitudEpicentro.Name = "c_latitudEpicentro";
            // 
            // c_latitud
            // 
            c_latitud.HeaderText = "Latitud Hipocentro";
            c_latitud.Name = "c_latitud";
            // 
            // c_LongitudEpicentro
            // 
            c_LongitudEpicentro.HeaderText = "Longitud Epicentro";
            c_LongitudEpicentro.Name = "c_LongitudEpicentro";
            // 
            // c_longitudHipocentro
            // 
            c_longitudHipocentro.HeaderText = "Longitud Hipocentro";
            c_longitudHipocentro.Name = "c_longitudHipocentro";
            // 
            // c_Magnitud
            // 
            c_Magnitud.HeaderText = "Magnitud";
            c_Magnitud.Name = "c_Magnitud";
            // 
            // c_estado
            // 
            c_estado.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            c_estado.HeaderText = "Estado";
            c_estado.Name = "c_estado";
            // 
            // btn_revisar
            // 
            btn_revisar.Location = new Point(520, 431);
            btn_revisar.Name = "btn_revisar";
            btn_revisar.Size = new Size(134, 49);
            btn_revisar.TabIndex = 2;
            btn_revisar.Text = "Revisar";
            btn_revisar.UseVisualStyleBackColor = true;
            btn_revisar.Click += btn_revisar_Click;
            // 
            // btn_Cancelar
            // 
            btn_Cancelar.Location = new Point(707, 431);
            btn_Cancelar.Name = "btn_Cancelar";
            btn_Cancelar.Size = new Size(134, 49);
            btn_Cancelar.TabIndex = 3;
            btn_Cancelar.Text = "Cancelar";
            btn_Cancelar.UseVisualStyleBackColor = true;
            // 
            // lblEventoSeleccionado
            // 
            lblEventoSeleccionado.AutoSize = true;
            lblEventoSeleccionado.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblEventoSeleccionado.Location = new Point(223, 23);
            lblEventoSeleccionado.Name = "lblEventoSeleccionado";
            lblEventoSeleccionado.Size = new Size(122, 15);
            lblEventoSeleccionado.TabIndex = 4;
            lblEventoSeleccionado.Text = "Evento Seleccionado";
            lblEventoSeleccionado.Visible = false;
            // 
            // dgvEventoSeleccionado
            // 
            dgvEventoSeleccionado.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEventoSeleccionado.Location = new Point(48, 140);
            dgvEventoSeleccionado.Name = "dgvEventoSeleccionado";
            dgvEventoSeleccionado.RowTemplate.Height = 25;
            dgvEventoSeleccionado.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEventoSeleccionado.Size = new Size(861, 190);
            dgvEventoSeleccionado.TabIndex = 5;
            dgvEventoSeleccionado.Visible = false;
            // 
            // btnModificarAlcance
            // 
            btnModificarAlcance.Location = new Point(342, 55);
            btnModificarAlcance.Name = "btnModificarAlcance";
            btnModificarAlcance.Size = new Size(68, 23);
            btnModificarAlcance.TabIndex = 6;
            btnModificarAlcance.Text = "Modificar";
            btnModificarAlcance.UseVisualStyleBackColor = true;
            btnModificarAlcance.Click += button1_Click;
            // 
            // gbox_DatosAModificar
            // 
            gbox_DatosAModificar.Controls.Add(txtbox_Origen);
            gbox_DatosAModificar.Controls.Add(txtbox_Alcance);
            gbox_DatosAModificar.Controls.Add(txtbox_Magnitud);
            gbox_DatosAModificar.Controls.Add(lblOrigen);
            gbox_DatosAModificar.Controls.Add(lblMagnitud);
            gbox_DatosAModificar.Controls.Add(lblAlcance);
            gbox_DatosAModificar.Controls.Add(btnModificarOrigen);
            gbox_DatosAModificar.Controls.Add(btnModificarMagnitud);
            gbox_DatosAModificar.Controls.Add(btnModificarAlcance);
            gbox_DatosAModificar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            gbox_DatosAModificar.Location = new Point(12, 403);
            gbox_DatosAModificar.Name = "gbox_DatosAModificar";
            gbox_DatosAModificar.Size = new Size(416, 113);
            gbox_DatosAModificar.TabIndex = 7;
            gbox_DatosAModificar.TabStop = false;
            gbox_DatosAModificar.Text = "Datos a modificar";
            gbox_DatosAModificar.Visible = false;
            // 
            // txtbox_Origen
            // 
            txtbox_Origen.Location = new Point(101, 85);
            txtbox_Origen.Name = "txtbox_Origen";
            txtbox_Origen.Size = new Size(235, 23);
            txtbox_Origen.TabIndex = 14;
            // 
            // txtbox_Alcance
            // 
            txtbox_Alcance.Location = new Point(101, 56);
            txtbox_Alcance.Name = "txtbox_Alcance";
            txtbox_Alcance.Size = new Size(235, 23);
            txtbox_Alcance.TabIndex = 13;
            // 
            // txtbox_Magnitud
            // 
            txtbox_Magnitud.Location = new Point(101, 27);
            txtbox_Magnitud.Name = "txtbox_Magnitud";
            txtbox_Magnitud.Size = new Size(235, 23);
            txtbox_Magnitud.TabIndex = 12;
            // 
            // lblOrigen
            // 
            lblOrigen.AutoSize = true;
            lblOrigen.Location = new Point(14, 92);
            lblOrigen.Name = "lblOrigen";
            lblOrigen.Size = new Size(48, 15);
            lblOrigen.TabIndex = 11;
            lblOrigen.Text = "Origen:";
            // 
            // lblMagnitud
            // 
            lblMagnitud.AutoSize = true;
            lblMagnitud.Location = new Point(14, 30);
            lblMagnitud.Name = "lblMagnitud";
            lblMagnitud.Size = new Size(63, 15);
            lblMagnitud.TabIndex = 10;
            lblMagnitud.Text = "Magnitud:";
            // 
            // lblAlcance
            // 
            lblAlcance.AutoSize = true;
            lblAlcance.Location = new Point(14, 59);
            lblAlcance.Name = "lblAlcance";
            lblAlcance.Size = new Size(53, 15);
            lblAlcance.TabIndex = 9;
            lblAlcance.Text = "Alcance:";
            // 
            // btnModificarOrigen
            // 
            btnModificarOrigen.Location = new Point(342, 84);
            btnModificarOrigen.Name = "btnModificarOrigen";
            btnModificarOrigen.Size = new Size(68, 23);
            btnModificarOrigen.TabIndex = 8;
            btnModificarOrigen.Text = "Modificar asd";
            btnModificarOrigen.UseVisualStyleBackColor = true;
            btnModificarOrigen.Click += btnModificarOrigen_Click;
            // 
            // btnModificarMagnitud
            // 
            btnModificarMagnitud.Location = new Point(342, 28);
            btnModificarMagnitud.Name = "btnModificarMagnitud";
            btnModificarMagnitud.Size = new Size(68, 23);
            btnModificarMagnitud.TabIndex = 7;
            btnModificarMagnitud.Text = "Modificar";
            btnModificarMagnitud.UseVisualStyleBackColor = true;
            btnModificarMagnitud.Click += btnModificarMagnitud_Click;
            // 
            // btn_VisualizarMapa
            // 
            btn_VisualizarMapa.Location = new Point(473, 517);
            btn_VisualizarMapa.Name = "btn_VisualizarMapa";
            btn_VisualizarMapa.Size = new Size(136, 29);
            btn_VisualizarMapa.TabIndex = 8;
            btn_VisualizarMapa.Text = "Visualizar Mapa";
            btn_VisualizarMapa.UseVisualStyleBackColor = true;
            btn_VisualizarMapa.Visible = false;
            // 
            // btn_Confirmar
            // 
            btn_Confirmar.Location = new Point(638, 517);
            btn_Confirmar.Name = "btn_Confirmar";
            btn_Confirmar.Size = new Size(123, 30);
            btn_Confirmar.TabIndex = 9;
            btn_Confirmar.Text = "Confirmar";
            btn_Confirmar.UseVisualStyleBackColor = true;
            btn_Confirmar.Visible = false;
            btn_Confirmar.Click += tomarSeleccionAccionARealizar;
            // 
            // cmb_Acciones
            // 
            cmb_Acciones.FormattingEnabled = true;
            cmb_Acciones.Items.AddRange(new object[] { "Confirmar ", "Rechazar", "Solicitar revision" });
            cmb_Acciones.Location = new Point(533, 403);
            cmb_Acciones.Name = "cmb_Acciones";
            cmb_Acciones.Size = new Size(121, 23);
            cmb_Acciones.TabIndex = 10;
            cmb_Acciones.Visible = false;
            cmb_Acciones.SelectedIndexChanged += cmb_Acciones_SelectedIndexChanged;
            // 
            // lbl_acciones
            // 
            lbl_acciones.AutoSize = true;
            lbl_acciones.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lbl_acciones.Location = new Point(434, 406);
            lbl_acciones.Name = "lbl_acciones";
            lbl_acciones.Size = new Size(97, 15);
            lbl_acciones.TabIndex = 11;
            lbl_acciones.Text = "Accion a realizar";
            lbl_acciones.Visible = false;
            // 
            // lbl_Alcance
            // 
            lbl_Alcance.AutoSize = true;
            lbl_Alcance.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lbl_Alcance.Location = new Point(423, 23);
            lbl_Alcance.Name = "lbl_Alcance";
            lbl_Alcance.Size = new Size(52, 15);
            lbl_Alcance.TabIndex = 12;
            lbl_Alcance.Text = "Alcance:";
            lbl_Alcance.Visible = false;
            // 
            // lbl_Clasificacion
            // 
            lbl_Clasificacion.AutoSize = true;
            lbl_Clasificacion.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lbl_Clasificacion.Location = new Point(423, 44);
            lbl_Clasificacion.Name = "lbl_Clasificacion";
            lbl_Clasificacion.Size = new Size(77, 15);
            lbl_Clasificacion.TabIndex = 13;
            lbl_Clasificacion.Text = "Clasificacion:";
            lbl_Clasificacion.Visible = false;
            // 
            // lbl_Origen
            // 
            lbl_Origen.AutoSize = true;
            lbl_Origen.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lbl_Origen.Location = new Point(423, 71);
            lbl_Origen.Name = "lbl_Origen";
            lbl_Origen.Size = new Size(46, 15);
            lbl_Origen.TabIndex = 14;
            lbl_Origen.Text = "Origen:";
            lbl_Origen.Visible = false;
            // 
            // lbl_Estado
            // 
            lbl_Estado.AutoSize = true;
            lbl_Estado.Location = new Point(423, 95);
            lbl_Estado.Name = "lbl_Estado";
            lbl_Estado.Size = new Size(45, 15);
            lbl_Estado.TabIndex = 14;
            lbl_Estado.Text = "Estado:";
            lbl_Estado.Visible = false;
            // 
            // btnRechazar
            // 
            btnRechazar.Location = new Point(0, 0);
            btnRechazar.Name = "btnRechazar";
            btnRechazar.Size = new Size(75, 23);
            btnRechazar.TabIndex = 0;
            btnRechazar.Visible = false;
            // 
            // PantallaRegistrarResultadoDeRevisionManual
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(987, 572);
            Controls.Add(btnRechazar);
            Controls.Add(lbl_Origen);
            Controls.Add(lbl_Estado);
            Controls.Add(lbl_Clasificacion);
            Controls.Add(lbl_Alcance);
            Controls.Add(lbl_acciones);
            Controls.Add(cmb_Acciones);
            Controls.Add(btn_Confirmar);
            Controls.Add(btn_VisualizarMapa);
            Controls.Add(gbox_DatosAModificar);
            Controls.Add(dgvEventoSeleccionado);
            Controls.Add(lblEventoSeleccionado);
            Controls.Add(btn_Cancelar);
            Controls.Add(btn_revisar);
            Controls.Add(dgvEventosPendientes);
            Controls.Add(lbl_eventosPtesRevision);
            Name = "PantallaRegistrarResultadoDeRevisionManual";
            Text = "PantallaRegistrarResultadoDeRevisionManual";
            ((System.ComponentModel.ISupportInitialize)dgvEventosPendientes).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvEventoSeleccionado).EndInit();
            gbox_DatosAModificar.ResumeLayout(false);
            gbox_DatosAModificar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_eventosPtesRevision;
        private DataGridView dgvEventosPendientes;
        private Button btn_revisar;
        private Button btn_Cancelar;
        private Label lblEventoSeleccionado;
        private DataGridView dgvEventoSeleccionado;
        private Button btnModificarAlcance;
        private GroupBox gbox_DatosAModificar;
        private TextBox txtbox_Origen;
        private TextBox txtbox_Alcance;
        private TextBox textBox1;
        private Label lblOrigen;
        private Label lblMagnitud;
        private Label lblAlcance;
        private Button btnModificarOrigen;
        private Button btnModificarMagnitud;
        private Button btn_VisualizarMapa;
        private Button btn_Confirmar;
        private ComboBox cmb_Acciones;
        private Label lbl_acciones;
        private Label lbl_Alcance;
        private Label lbl_Estado;
        private Label lbl_Clasificacion;
        private Label lbl_Origen;
        private TextBox txtbox_Magnitud;
        private Button btnRechazar;
        private DataGridViewTextBoxColumn c_fechaOcurrencia;
        private DataGridViewTextBoxColumn c_latitudEpicentro;
        private DataGridViewTextBoxColumn c_latitud;
        private DataGridViewTextBoxColumn c_LongitudEpicentro;
        private DataGridViewTextBoxColumn c_longitudHipocentro;
        private DataGridViewTextBoxColumn c_Magnitud;
        private DataGridViewTextBoxColumn c_estado;
    }
}