namespace Obligatorio.Formularios
{
    partial class FormEquipo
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
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            lblObservacion = new Label();
            txtObservacion = new TextBox();
            dtpFecha = new DateTimePicker();
            lblFecha = new Label();
            cbTipoEquipamiento = new ComboBox();
            lblTipoEquipamiento = new Label();
            lblDeposito = new Label();
            cbDeposito = new ComboBox();
            lblEstado = new Label();
            cbEstado = new ComboBox();
            btnGuardar = new Button();
            btnListar = new Button();
            dgvEquipos = new DataGridView();
            btnModificar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).BeginInit();
            SuspendLayout();
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(12, 19);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(58, 20);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Codigo";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(32, 42);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(334, 27);
            txtCodigo.TabIndex = 0;
            // 
            // lblObservacion
            // 
            lblObservacion.AutoSize = true;
            lblObservacion.Location = new Point(12, 83);
            lblObservacion.Name = "lblObservacion";
            lblObservacion.Size = new Size(91, 20);
            lblObservacion.TabIndex = 2;
            lblObservacion.Text = "Observacion";
            // 
            // txtObservacion
            // 
            txtObservacion.Location = new Point(32, 106);
            txtObservacion.Multiline = true;
            txtObservacion.Name = "txtObservacion";
            txtObservacion.Size = new Size(334, 90);
            txtObservacion.TabIndex = 1;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(32, 222);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(334, 27);
            dtpFecha.TabIndex = 2;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(12, 199);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(47, 20);
            lblFecha.TabIndex = 5;
            lblFecha.Text = "Fecha";
            // 
            // cbTipoEquipamiento
            // 
            cbTipoEquipamiento.FormattingEnabled = true;
            cbTipoEquipamiento.Location = new Point(422, 42);
            cbTipoEquipamiento.Name = "cbTipoEquipamiento";
            cbTipoEquipamiento.Size = new Size(151, 28);
            cbTipoEquipamiento.TabIndex = 3;
            // 
            // lblTipoEquipamiento
            // 
            lblTipoEquipamiento.AutoSize = true;
            lblTipoEquipamiento.Location = new Point(405, 19);
            lblTipoEquipamiento.Name = "lblTipoEquipamiento";
            lblTipoEquipamiento.Size = new Size(136, 20);
            lblTipoEquipamiento.TabIndex = 7;
            lblTipoEquipamiento.Text = "Tipo Equipamiento";
            // 
            // lblDeposito
            // 
            lblDeposito.AutoSize = true;
            lblDeposito.Location = new Point(405, 84);
            lblDeposito.Name = "lblDeposito";
            lblDeposito.Size = new Size(70, 20);
            lblDeposito.TabIndex = 9;
            lblDeposito.Text = "Deposito";
            // 
            // cbDeposito
            // 
            cbDeposito.FormattingEnabled = true;
            cbDeposito.Location = new Point(422, 107);
            cbDeposito.Name = "cbDeposito";
            cbDeposito.Size = new Size(151, 28);
            cbDeposito.TabIndex = 4;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(405, 155);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(54, 20);
            lblEstado.TabIndex = 11;
            lblEstado.Text = "Estado";
            // 
            // cbEstado
            // 
            cbEstado.FormattingEnabled = true;
            cbEstado.Location = new Point(422, 178);
            cbEstado.Name = "cbEstado";
            cbEstado.Size = new Size(151, 28);
            cbEstado.TabIndex = 5;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(144, 255);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 6;
            btnGuardar.Text = "Guardar Equipo";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnListar
            // 
            btnListar.Location = new Point(259, 255);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(111, 29);
            btnListar.TabIndex = 7;
            btnListar.Text = "Listar Equipo";
            btnListar.UseVisualStyleBackColor = true;
            btnListar.Click += btnListar_Click;
            // 
            // dgvEquipos
            // 
            dgvEquipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipos.Location = new Point(14, 290);
            dgvEquipos.Name = "dgvEquipos";
            dgvEquipos.RowHeadersVisible = false;
            dgvEquipos.RowHeadersWidth = 51;
            dgvEquipos.Size = new Size(595, 153);
            dgvEquipos.TabIndex = 14;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(376, 255);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(136, 29);
            btnModificar.TabIndex = 8;
            btnModificar.Text = "Modificar Equipo";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += this.btnModificar_Click;
            // 
            // FormEquipo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(621, 455);
            Controls.Add(btnModificar);
            Controls.Add(dgvEquipos);
            Controls.Add(btnListar);
            Controls.Add(btnGuardar);
            Controls.Add(lblEstado);
            Controls.Add(cbEstado);
            Controls.Add(lblDeposito);
            Controls.Add(cbDeposito);
            Controls.Add(lblTipoEquipamiento);
            Controls.Add(cbTipoEquipamiento);
            Controls.Add(lblFecha);
            Controls.Add(dtpFecha);
            Controls.Add(txtObservacion);
            Controls.Add(lblObservacion);
            Controls.Add(txtCodigo);
            Controls.Add(lblCodigo);
            Name = "FormEquipo";
            Text = "Equipamientos";
            WindowState = FormWindowState.Maximized;
            Load += FormEquipo_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCodigo;
        private TextBox txtCodigo;
        private Label lblObservacion;
        private TextBox txtObservacion;
        private DateTimePicker dtpFecha;
        private Label lblFecha;
        private ComboBox cbTipoEquipamiento;
        private Label lblTipoEquipamiento;
        private Label lblDeposito;
        private ComboBox cbDeposito;
        private Label lblEstado;
        private ComboBox cbEstado;
        private Button btnGuardar;
        private Button btnListar;
        private DataGridView dgvEquipos;
        private Button btnModificar;
    }
}