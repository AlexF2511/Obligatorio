namespace Obligatorio.Formularios
{
    partial class FormCliente
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtNombre = new TextBox();
            btnGuardar = new Button();
            lblNombre = new Label();
            lblDocumento = new Label();
            txtDocumento = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblDireccion = new Label();
            txtDireccion = new TextBox();
            dgvClientes = new DataGridView();
            btnListar = new Button();
            btnEditar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(49, 38);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(550, 27);
            txtNombre.TabIndex = 0;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(116, 286);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(110, 29);
            btnGuardar.TabIndex = 5;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(12, 15);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 6;
            lblNombre.Text = "Nombre:";
            // 
            // lblDocumento
            // 
            lblDocumento.AutoSize = true;
            lblDocumento.Location = new Point(12, 68);
            lblDocumento.Name = "lblDocumento";
            lblDocumento.Size = new Size(123, 20);
            lblDocumento.TabIndex = 8;
            lblDocumento.Text = "Documento/RUT:";
            // 
            // txtDocumento
            // 
            txtDocumento.Location = new Point(49, 91);
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(550, 27);
            txtDocumento.TabIndex = 1;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(12, 121);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(70, 20);
            lblTelefono.TabIndex = 10;
            lblTelefono.Text = "Telefono:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(49, 144);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(550, 27);
            txtTelefono.TabIndex = 2;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(12, 174);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(49, 20);
            lblEmail.TabIndex = 12;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(49, 197);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(550, 27);
            txtEmail.TabIndex = 3;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(12, 227);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(75, 20);
            lblDireccion.TabIndex = 14;
            lblDireccion.Text = "Direccion:";
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(49, 250);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(550, 27);
            txtDireccion.TabIndex = 4;
            // 
            // dgvClientes
            // 
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(21, 321);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.RowHeadersWidth = 51;
            dgvClientes.Size = new Size(584, 154);
            dgvClientes.TabIndex = 7;
            // 
            // btnListar
            // 
            btnListar.Location = new Point(270, 286);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(110, 29);
            btnListar.TabIndex = 6;
            btnListar.Text = "Listar Clientes";
            btnListar.UseVisualStyleBackColor = true;
            btnListar.Click += btnListar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(407, 286);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(136, 29);
            btnEditar.TabIndex = 7;
            btnEditar.Text = "Modificar Cliente";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // FormCliente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(619, 484);
            Controls.Add(btnEditar);
            Controls.Add(btnListar);
            Controls.Add(dgvClientes);
            Controls.Add(lblDireccion);
            Controls.Add(txtDireccion);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblTelefono);
            Controls.Add(txtTelefono);
            Controls.Add(lblDocumento);
            Controls.Add(txtDocumento);
            Controls.Add(lblNombre);
            Controls.Add(btnGuardar);
            Controls.Add(txtNombre);
            Name = "FormCliente";
            Text = "Clientes";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private Button btnGuardar;
        private Label lblNombre;
        private Label lblDocumento;
        private TextBox txtDocumento;
        private Label lblTelefono;
        private TextBox txtTelefono;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblDireccion;
        private TextBox txtDireccion;
        private DataGridView dgvClientes;
        private Button btnListar;
        private Button btnEditar;
    }
}
