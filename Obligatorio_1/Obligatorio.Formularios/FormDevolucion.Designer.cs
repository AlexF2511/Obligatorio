namespace Obligatorio.Formularios
{
    partial class FormDevolucion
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
            lblContrataciones = new Label();
            cmbContratacion = new ComboBox();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblEstado = new Label();
            txtEstado = new TextBox();
            txtUbicacion = new TextBox();
            lblUbicacion = new Label();
            txtDanios = new TextBox();
            lblDanios = new Label();
            txtFaltantes = new TextBox();
            lblFaltantes = new Label();
            lblRequiereMantenimiento = new Label();
            chkMantenimiento = new CheckBox();
            txtCargos = new TextBox();
            lblCargos = new Label();
            btnRegistrar = new Button();
            dgvDevoluciones = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvDevoluciones).BeginInit();
            SuspendLayout();
            // 
            // lblContrataciones
            // 
            lblContrataciones.AutoSize = true;
            lblContrataciones.Location = new Point(12, 9);
            lblContrataciones.Name = "lblContrataciones";
            lblContrataciones.Size = new Size(111, 20);
            lblContrataciones.TabIndex = 0;
            lblContrataciones.Text = "Contrataciones:";
            // 
            // cmbContratacion
            // 
            cmbContratacion.FormattingEnabled = true;
            cmbContratacion.Location = new Point(33, 32);
            cmbContratacion.Name = "cmbContratacion";
            cmbContratacion.Size = new Size(273, 28);
            cmbContratacion.TabIndex = 0;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(12, 63);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(50, 20);
            lblFecha.TabIndex = 1;
            lblFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(33, 86);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(273, 27);
            dtpFecha.TabIndex = 1;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(12, 116);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(57, 20);
            lblEstado.TabIndex = 2;
            lblEstado.Text = "Estado:";
            // 
            // txtEstado
            // 
            txtEstado.Location = new Point(33, 139);
            txtEstado.Name = "txtEstado";
            txtEstado.Size = new Size(273, 27);
            txtEstado.TabIndex = 2;
            // 
            // txtUbicacion
            // 
            txtUbicacion.Location = new Point(33, 192);
            txtUbicacion.Name = "txtUbicacion";
            txtUbicacion.Size = new Size(273, 27);
            txtUbicacion.TabIndex = 3;
            // 
            // lblUbicacion
            // 
            lblUbicacion.AutoSize = true;
            lblUbicacion.Location = new Point(12, 169);
            lblUbicacion.Name = "lblUbicacion";
            lblUbicacion.Size = new Size(78, 20);
            lblUbicacion.TabIndex = 4;
            lblUbicacion.Text = "Ubicacion:";
            // 
            // txtDanios
            // 
            txtDanios.Location = new Point(515, 32);
            txtDanios.Name = "txtDanios";
            txtDanios.Size = new Size(273, 27);
            txtDanios.TabIndex = 4;
            // 
            // lblDanios
            // 
            lblDanios.AutoSize = true;
            lblDanios.Location = new Point(494, 9);
            lblDanios.Name = "lblDanios";
            lblDanios.Size = new Size(54, 20);
            lblDanios.TabIndex = 6;
            lblDanios.Text = "Daños:";
            // 
            // txtFaltantes
            // 
            txtFaltantes.Location = new Point(515, 86);
            txtFaltantes.Name = "txtFaltantes";
            txtFaltantes.Size = new Size(273, 27);
            txtFaltantes.TabIndex = 5;
            // 
            // lblFaltantes
            // 
            lblFaltantes.AutoSize = true;
            lblFaltantes.Location = new Point(494, 63);
            lblFaltantes.Name = "lblFaltantes";
            lblFaltantes.Size = new Size(70, 20);
            lblFaltantes.TabIndex = 8;
            lblFaltantes.Text = "Faltantes:";
            // 
            // lblRequiereMantenimiento
            // 
            lblRequiereMantenimiento.AutoSize = true;
            lblRequiereMantenimiento.Location = new Point(494, 129);
            lblRequiereMantenimiento.Name = "lblRequiereMantenimiento";
            lblRequiereMantenimiento.Size = new Size(176, 20);
            lblRequiereMantenimiento.TabIndex = 9;
            lblRequiereMantenimiento.Text = "Requiere mantenimiento:";
            // 
            // chkMantenimiento
            // 
            chkMantenimiento.AutoSize = true;
            chkMantenimiento.Location = new Point(686, 132);
            chkMantenimiento.Name = "chkMantenimiento";
            chkMantenimiento.Size = new Size(18, 17);
            chkMantenimiento.TabIndex = 6;
            chkMantenimiento.UseVisualStyleBackColor = true;
            // 
            // txtCargos
            // 
            txtCargos.Location = new Point(515, 192);
            txtCargos.Name = "txtCargos";
            txtCargos.Size = new Size(273, 27);
            txtCargos.TabIndex = 7;
            // 
            // lblCargos
            // 
            lblCargos.AutoSize = true;
            lblCargos.Location = new Point(494, 169);
            lblCargos.Name = "lblCargos";
            lblCargos.Size = new Size(58, 20);
            lblCargos.TabIndex = 11;
            lblCargos.Text = "Cargos:";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(360, 229);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(94, 29);
            btnRegistrar.TabIndex = 8;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // dgvDevoluciones
            // 
            dgvDevoluciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDevoluciones.Location = new Point(12, 264);
            dgvDevoluciones.Name = "dgvDevoluciones";
            dgvDevoluciones.RowHeadersWidth = 51;
            dgvDevoluciones.Size = new Size(776, 174);
            dgvDevoluciones.TabIndex = 9;
            // 
            // FormDevolucion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvDevoluciones);
            Controls.Add(btnRegistrar);
            Controls.Add(txtCargos);
            Controls.Add(lblCargos);
            Controls.Add(chkMantenimiento);
            Controls.Add(lblRequiereMantenimiento);
            Controls.Add(txtFaltantes);
            Controls.Add(lblFaltantes);
            Controls.Add(txtDanios);
            Controls.Add(lblDanios);
            Controls.Add(txtUbicacion);
            Controls.Add(lblUbicacion);
            Controls.Add(txtEstado);
            Controls.Add(lblEstado);
            Controls.Add(dtpFecha);
            Controls.Add(lblFecha);
            Controls.Add(cmbContratacion);
            Controls.Add(lblContrataciones);
            MaximizeBox = false;
            Name = "FormDevolucion";
            Text = "FormDevolucion";
            WindowState = FormWindowState.Maximized;
            Load += FormDevolucion_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDevoluciones).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblContrataciones;
        private ComboBox cmbContratacion;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblEstado;
        private TextBox txtEstado;
        private TextBox txtUbicacion;
        private Label lblUbicacion;
        private TextBox txtDanios;
        private Label lblDanios;
        private TextBox txtFaltantes;
        private Label lblFaltantes;
        private Label lblRequiereMantenimiento;
        private CheckBox chkMantenimiento;
        private TextBox txtCargos;
        private Label lblCargos;
        private Button btnRegistrar;
        private DataGridView dgvDevoluciones;
    }
}