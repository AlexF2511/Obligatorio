namespace Obligatorio.Formularios
{
    partial class FormDeposito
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
            txtNombre = new TextBox();
            lblNombre = new Label();
            lblDireccion = new Label();
            txtDireccion = new TextBox();
            lblDescripcion = new Label();
            txtDescripcion = new TextBox();
            dgvDepositos = new DataGridView();
            btnGuardar = new Button();
            btnListar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDepositos).BeginInit();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(46, 38);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(550, 27);
            txtNombre.TabIndex = 0;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(12, 15);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(64, 20);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre";
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(12, 68);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(72, 20);
            lblDireccion.TabIndex = 3;
            lblDireccion.Text = "Direccion";
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(46, 91);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(550, 27);
            txtDireccion.TabIndex = 1;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(12, 121);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(87, 20);
            lblDescripcion.TabIndex = 5;
            lblDescripcion.Text = "Descripcion";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(46, 144);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(550, 27);
            txtDescripcion.TabIndex = 2;
            // 
            // dgvDepositos
            // 
            dgvDepositos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDepositos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDepositos.Location = new Point(12, 302);
            dgvDepositos.Name = "dgvDepositos";
            dgvDepositos.RowHeadersWidth = 51;
            dgvDepositos.Size = new Size(584, 136);
            dgvDepositos.TabIndex = 5;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Segoe UI", 10F);
            btnGuardar.Location = new Point(163, 214);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(141, 34);
            btnGuardar.TabIndex = 3;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnListar
            // 
            btnListar.Font = new Font("Segoe UI", 10F);
            btnListar.Location = new Point(333, 214);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(141, 34);
            btnListar.TabIndex = 4;
            btnListar.Text = "Listar Depositos";
            btnListar.UseVisualStyleBackColor = true;
            btnListar.Click += btnListar_Click;
            // 
            // FormDeposito
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(614, 450);
            Controls.Add(btnListar);
            Controls.Add(btnGuardar);
            Controls.Add(dgvDepositos);
            Controls.Add(lblDescripcion);
            Controls.Add(txtDescripcion);
            Controls.Add(lblDireccion);
            Controls.Add(txtDireccion);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Name = "FormDeposito";
            Text = "Depositos";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dgvDepositos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private Label lblNombre;
        private Label lblDireccion;
        private TextBox txtDireccion;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private DataGridView dgvDepositos;
        private Button btnGuardar;
        private Button btnListar;
    }
}