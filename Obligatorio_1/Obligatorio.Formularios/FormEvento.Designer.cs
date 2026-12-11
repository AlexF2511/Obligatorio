namespace Obligatorio.Formularios
{
    partial class FormEvento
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
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            dtpHoraInicio = new DateTimePicker();
            lblHoraInicio = new Label();
            dtpHoraFin = new DateTimePicker();
            lblHoraFin = new Label();
            lblUbicacion = new Label();
            txtUbicacion = new TextBox();
            txtCantAsist = new TextBox();
            lblCantAsist = new Label();
            lblCliente = new Label();
            cmbCliente = new ComboBox();
            cmbTipoEvento = new ComboBox();
            lblTipoEvento = new Label();
            btnGuardar = new Button();
            btnListar = new Button();
            dgvEventos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvEventos).BeginInit();
            SuspendLayout();
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(12, 9);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 0;
            lblFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(30, 32);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(312, 27);
            dtpFecha.TabIndex = 1;
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.Format = DateTimePickerFormat.Time;
            dtpHoraInicio.Location = new Point(30, 85);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.Size = new Size(101, 27);
            dtpHoraInicio.TabIndex = 3;
            // 
            // lblHoraInicio
            // 
            lblHoraInicio.AutoSize = true;
            lblHoraInicio.Location = new Point(12, 62);
            lblHoraInicio.Name = "lblHoraInicio";
            lblHoraInicio.Size = new Size(85, 20);
            lblHoraInicio.TabIndex = 2;
            lblHoraInicio.Text = "Hora Inicio:";
            // 
            // dtpHoraFin
            // 
            dtpHoraFin.Format = DateTimePickerFormat.Time;
            dtpHoraFin.Location = new Point(30, 138);
            dtpHoraFin.Name = "dtpHoraFin";
            dtpHoraFin.Size = new Size(101, 27);
            dtpHoraFin.TabIndex = 5;
            // 
            // lblHoraFin
            // 
            lblHoraFin.AutoSize = true;
            lblHoraFin.Location = new Point(12, 115);
            lblHoraFin.Name = "lblHoraFin";
            lblHoraFin.Size = new Size(68, 20);
            lblHoraFin.TabIndex = 4;
            lblHoraFin.Text = "Hora Fin:";
            // 
            // lblUbicacion
            // 
            lblUbicacion.AutoSize = true;
            lblUbicacion.Location = new Point(12, 168);
            lblUbicacion.Name = "lblUbicacion";
            lblUbicacion.Size = new Size(78, 20);
            lblUbicacion.TabIndex = 6;
            lblUbicacion.Text = "Ubicacion:";
            // 
            // txtUbicacion
            // 
            txtUbicacion.Location = new Point(30, 191);
            txtUbicacion.Name = "txtUbicacion";
            txtUbicacion.Size = new Size(312, 27);
            txtUbicacion.TabIndex = 7;
            // 
            // txtCantAsist
            // 
            txtCantAsist.Location = new Point(469, 139);
            txtCantAsist.Name = "txtCantAsist";
            txtCantAsist.Size = new Size(72, 27);
            txtCantAsist.TabIndex = 9;
            // 
            // lblCantAsist
            // 
            lblCantAsist.AutoSize = true;
            lblCantAsist.Location = new Point(450, 116);
            lblCantAsist.Name = "lblCantAsist";
            lblCantAsist.Size = new Size(161, 20);
            lblCantAsist.TabIndex = 8;
            lblCantAsist.Text = "Cantidad de asistentes:";
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(450, 9);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(58, 20);
            lblCliente.TabIndex = 10;
            lblCliente.Text = "Cliente:";
            // 
            // cmbCliente
            // 
            cmbCliente.FormattingEnabled = true;
            cmbCliente.Location = new Point(469, 31);
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Size = new Size(161, 28);
            cmbCliente.TabIndex = 11;
            // 
            // cmbTipoEvento
            // 
            cmbTipoEvento.FormattingEnabled = true;
            cmbTipoEvento.Location = new Point(469, 85);
            cmbTipoEvento.Name = "cmbTipoEvento";
            cmbTipoEvento.Size = new Size(161, 28);
            cmbTipoEvento.TabIndex = 13;
            // 
            // lblTipoEvento
            // 
            lblTipoEvento.AutoSize = true;
            lblTipoEvento.Location = new Point(450, 63);
            lblTipoEvento.Name = "lblTipoEvento";
            lblTipoEvento.Size = new Size(91, 20);
            lblTipoEvento.TabIndex = 12;
            lblTipoEvento.Text = "Tipo Evento:";
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(219, 238);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 14;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnListar
            // 
            btnListar.Location = new Point(353, 238);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(94, 29);
            btnListar.TabIndex = 15;
            btnListar.Text = "Listar";
            btnListar.UseVisualStyleBackColor = true;
            btnListar.Click += btnListar_Click;
            // 
            // dgvEventos
            // 
            dgvEventos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEventos.Location = new Point(12, 273);
            dgvEventos.Name = "dgvEventos";
            dgvEventos.RowHeadersWidth = 51;
            dgvEventos.Size = new Size(618, 165);
            dgvEventos.TabIndex = 16;
            // 
            // FormEvento
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(642, 450);
            Controls.Add(dgvEventos);
            Controls.Add(btnListar);
            Controls.Add(btnGuardar);
            Controls.Add(cmbTipoEvento);
            Controls.Add(lblTipoEvento);
            Controls.Add(cmbCliente);
            Controls.Add(lblCliente);
            Controls.Add(txtCantAsist);
            Controls.Add(lblCantAsist);
            Controls.Add(txtUbicacion);
            Controls.Add(lblUbicacion);
            Controls.Add(dtpHoraFin);
            Controls.Add(lblHoraFin);
            Controls.Add(dtpHoraInicio);
            Controls.Add(lblHoraInicio);
            Controls.Add(dtpFecha);
            Controls.Add(lblFecha);
            Name = "FormEvento";
            Text = "Evento";
            WindowState = FormWindowState.Maximized;
            Load += FormEvento_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEventos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private DateTimePicker dtpHoraInicio;
        private Label lblHoraInicio;
        private DateTimePicker dtpHoraFin;
        private Label lblHoraFin;
        private Label lblUbicacion;
        private TextBox txtUbicacion;
        private TextBox txtCantAsist;
        private Label lblCantAsist;
        private Label lblCliente;
        private ComboBox cmbCliente;
        private ComboBox cmbTipoEvento;
        private Label lblTipoEvento;
        private Button btnGuardar;
        private Button btnListar;
        private DataGridView dgvEventos;
    }
}