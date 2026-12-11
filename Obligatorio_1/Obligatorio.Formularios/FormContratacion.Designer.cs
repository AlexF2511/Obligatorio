namespace Obligatorio.Formularios
{
    partial class FormContratacion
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
            this.dgvSolicitudesAceptadas = new DataGridView();
            dtpFechaInicio = new DateTimePicker();
            lblFechaInicio = new Label();
            label1 = new Label();
            dtpFechaFin = new DateTimePicker();
            btnGenerarContratacion = new Button();
            dgvContrataciones = new DataGridView();
            btnListarContrataciones = new Button();
            ((System.ComponentModel.ISupportInitialize)this.dgvSolicitudesAceptadas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvContrataciones).BeginInit();
            SuspendLayout();
            // 
            // dgvSolicitudesAceptadas
            // 
            this.dgvSolicitudesAceptadas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSolicitudesAceptadas.Location = new Point(12, 12);
            this.dgvSolicitudesAceptadas.Name = "dgvSolicitudesAceptadas";
            this.dgvSolicitudesAceptadas.RowHeadersWidth = 51;
            this.dgvSolicitudesAceptadas.Size = new Size(776, 137);
            this.dgvSolicitudesAceptadas.TabIndex = 0;
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Location = new Point(30, 175);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(355, 27);
            dtpFechaInicio.TabIndex = 1;
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.Location = new Point(12, 152);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Size = new Size(90, 20);
            lblFechaInicio.TabIndex = 2;
            lblFechaInicio.Text = "Fecha inicio:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(415, 152);
            label1.Name = "label1";
            label1.Size = new Size(71, 20);
            label1.TabIndex = 4;
            label1.Text = "Fecha fin:";
            // 
            // dtpFechaFin
            // 
            dtpFechaFin.Location = new Point(433, 175);
            dtpFechaFin.Name = "dtpFechaFin";
            dtpFechaFin.Size = new Size(355, 27);
            dtpFechaFin.TabIndex = 3;
            // 
            // btnGenerarContratacion
            // 
            btnGenerarContratacion.Location = new Point(12, 208);
            btnGenerarContratacion.Name = "btnGenerarContratacion";
            btnGenerarContratacion.Size = new Size(170, 29);
            btnGenerarContratacion.TabIndex = 5;
            btnGenerarContratacion.Text = "Generar contratacion";
            btnGenerarContratacion.UseVisualStyleBackColor = true;
            btnGenerarContratacion.Click += btnGenerarContratacion_Click;
            // 
            // dgvContrataciones
            // 
            dgvContrataciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContrataciones.Location = new Point(12, 243);
            dgvContrataciones.Name = "dgvContrataciones";
            dgvContrataciones.RowHeadersWidth = 51;
            dgvContrataciones.Size = new Size(776, 137);
            dgvContrataciones.TabIndex = 6;
            // 
            // btnListarContrataciones
            // 
            btnListarContrataciones.Location = new Point(12, 386);
            btnListarContrataciones.Name = "btnListarContrataciones";
            btnListarContrataciones.Size = new Size(170, 29);
            btnListarContrataciones.TabIndex = 7;
            btnListarContrataciones.Text = "Listar contrataciones";
            btnListarContrataciones.UseVisualStyleBackColor = true;
            btnListarContrataciones.Click += btnListarContrataciones_Click;
            // 
            // FormContratacion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnListarContrataciones);
            Controls.Add(dgvContrataciones);
            Controls.Add(btnGenerarContratacion);
            Controls.Add(label1);
            Controls.Add(dtpFechaFin);
            Controls.Add(lblFechaInicio);
            Controls.Add(dtpFechaInicio);
            Controls.Add(this.dgvSolicitudesAceptadas);
            MaximizeBox = false;
            Name = "FormContratacion";
            Text = "FormContratacion";
            WindowState = FormWindowState.Maximized;
            Load += FormContratacion_Load;
            ((System.ComponentModel.ISupportInitialize)this.dgvSolicitudesAceptadas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvContrataciones).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvSolicitudesAceptadas;
        private DateTimePicker dtpFechaInicio;
        private Label lblFechaInicio;
        private Label label1;
        private DateTimePicker dtpFechaFin;
        private Button btnGenerarContratacion;
        private DataGridView dgvContrataciones;
        private Button btnListarContrataciones;
    }
}