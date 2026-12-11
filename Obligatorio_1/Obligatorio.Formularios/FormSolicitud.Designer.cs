namespace Obligatorio.Formularios
{
    partial class FormSolicitud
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
            lblCliente = new Label();
            cmbCliente = new ComboBox();
            cmbEvento = new ComboBox();
            lblEvento = new Label();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblObservacion = new Label();
            txtObservacion = new TextBox();
            cmbTipoEquipo = new ComboBox();
            lblTipoEquipo = new Label();
            txtCantidad = new TextBox();
            lblCantidad = new Label();
            btnAgregarDetalle = new Button();
            dgvDetallesTemporales = new DataGridView();
            btnGuardarSolicitud = new Button();
            btnListarSolicitudes = new Button();
            dgvSolicitudes = new DataGridView();
            btnRechazar = new Button();
            btnAceptar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDetallesTemporales).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSolicitudes).BeginInit();
            SuspendLayout();
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(12, 9);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(58, 20);
            lblCliente.TabIndex = 0;
            lblCliente.Text = "Cliente:";
            // 
            // cmbCliente
            // 
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(30, 32);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(151, 28);
            cmbCliente.TabIndex = 1;
            // 
            // cmbEvento
            // 
            cmbEvento.FormattingEnabled = true;
            cmbEvento.Location = new Point(205, 32);
            cmbEvento.Name = "cmbEvento";
            cmbEvento.Size = new Size(151, 28);
            cmbEvento.TabIndex = 3;
            // 
            // lblEvento
            // 
            lblEvento.AutoSize = true;
            lblEvento.Location = new Point(187, 9);
            lblEvento.Name = "lblEvento";
            lblEvento.Size = new Size(57, 20);
            lblEvento.TabIndex = 2;
            lblEvento.Text = "Evento:";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(368, 9);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 4;
            lblFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(386, 32);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(275, 27);
            dtpFecha.TabIndex = 5;
            // 
            // lblObservacion
            // 
            lblObservacion.AutoSize = true;
            lblObservacion.Location = new Point(12, 63);
            lblObservacion.Name = "lblObservacion";
            lblObservacion.Size = new Size(94, 20);
            lblObservacion.TabIndex = 6;
            lblObservacion.Text = "Observacion:";
            // 
            // txtObservacion
            // 
            txtObservacion.Location = new Point(30, 86);
            txtObservacion.Name = "txtObservacion";
            txtObservacion.Size = new Size(758, 27);
            txtObservacion.TabIndex = 7;
            // 
            // cmbTipoEquipo
            // 
            cmbTipoEquipo.FormattingEnabled = true;
            cmbTipoEquipo.Location = new Point(30, 169);
            cmbTipoEquipo.Name = "cmbTipoEquipo";
            cmbTipoEquipo.Size = new Size(259, 28);
            cmbTipoEquipo.TabIndex = 9;
            // 
            // lblTipoEquipo
            // 
            lblTipoEquipo.AutoSize = true;
            lblTipoEquipo.Location = new Point(12, 146);
            lblTipoEquipo.Name = "lblTipoEquipo";
            lblTipoEquipo.Size = new Size(93, 20);
            lblTipoEquipo.TabIndex = 8;
            lblTipoEquipo.Text = "Tipo equipo:";
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(317, 169);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(258, 27);
            txtCantidad.TabIndex = 11;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(299, 146);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(72, 20);
            lblCantidad.TabIndex = 10;
            lblCantidad.Text = "Cantidad:";
            // 
            // btnAgregarDetalle
            // 
            btnAgregarDetalle.Location = new Point(600, 167);
            btnAgregarDetalle.Name = "btnAgregarDetalle";
            btnAgregarDetalle.Size = new Size(188, 29);
            btnAgregarDetalle.TabIndex = 12;
            btnAgregarDetalle.Text = "Agregar equipo a la lista";
            btnAgregarDetalle.UseVisualStyleBackColor = true;
            btnAgregarDetalle.Click += btnAgregarDetalle_Click;
            // 
            // dgvDetallesTemporales
            // 
            dgvDetallesTemporales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetallesTemporales.Location = new Point(12, 203);
            dgvDetallesTemporales.Name = "dgvDetallesTemporales";
            dgvDetallesTemporales.RowHeadersWidth = 51;
            dgvDetallesTemporales.Size = new Size(776, 104);
            dgvDetallesTemporales.TabIndex = 13;
            // 
            // btnGuardarSolicitud
            // 
            btnGuardarSolicitud.Location = new Point(244, 347);
            btnGuardarSolicitud.Name = "btnGuardarSolicitud";
            btnGuardarSolicitud.Size = new Size(134, 29);
            btnGuardarSolicitud.TabIndex = 14;
            btnGuardarSolicitud.Text = "Guardar solicitud";
            btnGuardarSolicitud.UseVisualStyleBackColor = true;
            btnGuardarSolicitud.Click += btnGuardarSolicitud_Click;
            // 
            // btnListarSolicitudes
            // 
            btnListarSolicitudes.Location = new Point(403, 347);
            btnListarSolicitudes.Name = "btnListarSolicitudes";
            btnListarSolicitudes.Size = new Size(129, 29);
            btnListarSolicitudes.TabIndex = 15;
            btnListarSolicitudes.Text = "Listar solicitudes";
            btnListarSolicitudes.UseVisualStyleBackColor = true;
            btnListarSolicitudes.Click += btnListarSolicitudes_Click;
            // 
            // dgvSolicitudes
            // 
            dgvSolicitudes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSolicitudes.Location = new Point(12, 382);
            dgvSolicitudes.Name = "dgvSolicitudes";
            dgvSolicitudes.RowHeadersWidth = 51;
            dgvSolicitudes.Size = new Size(776, 104);
            dgvSolicitudes.TabIndex = 16;
            // 
            // btnRechazar
            // 
            btnRechazar.Location = new Point(403, 492);
            btnRechazar.Name = "btnRechazar";
            btnRechazar.Size = new Size(137, 29);
            btnRechazar.TabIndex = 18;
            btnRechazar.Text = "Rechazar solicitud";
            btnRechazar.UseVisualStyleBackColor = true;
            btnRechazar.Click += btnRechazar_Click;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(244, 492);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(134, 29);
            btnAceptar.TabIndex = 17;
            btnAceptar.Text = "Aceptar solicitud";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // FormSolicitud
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 527);
            Controls.Add(btnRechazar);
            Controls.Add(btnAceptar);
            Controls.Add(dgvSolicitudes);
            Controls.Add(btnListarSolicitudes);
            Controls.Add(btnGuardarSolicitud);
            Controls.Add(dgvDetallesTemporales);
            Controls.Add(btnAgregarDetalle);
            Controls.Add(txtCantidad);
            Controls.Add(lblCantidad);
            Controls.Add(cmbTipoEquipo);
            Controls.Add(lblTipoEquipo);
            Controls.Add(txtObservacion);
            Controls.Add(lblObservacion);
            Controls.Add(dtpFecha);
            Controls.Add(lblFecha);
            Controls.Add(cmbEvento);
            Controls.Add(lblEvento);
            Controls.Add(cmbCliente);
            Controls.Add(lblCliente);
            Name = "FormSolicitud";
            Text = "FormSolicitud";
            WindowState = FormWindowState.Maximized;
            Load += FormSolicitud_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDetallesTemporales).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSolicitudes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCliente;
        private ComboBox cmbCliente;
        private ComboBox cmbEvento;
        private Label lblEvento;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblObservacion;
        private TextBox txtObservacion;
        private ComboBox cmbTipoEquipo;
        private Label lblTipoEquipo;
        private TextBox txtCantidad;
        private Label lblCantidad;
        private Button btnAgregarDetalle;
        private DataGridView dgvDetallesTemporales;
        private Button btnGuardarSolicitud;
        private Button btnListarSolicitudes;
        private DataGridView dgvSolicitudes;
        private Button button1;
        private Button btnAceptar;
        private Button btnRechazar;
    }
}