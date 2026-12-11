namespace Obligatorio.Formularios
{
    partial class FormPago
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
            cmbContratacion = new ComboBox();
            lblSaldo = new Label();
            lblImporte = new Label();
            txtImporte = new TextBox();
            lblMetodoDePago = new Label();
            btnRegistrarPago = new Button();
            dgvPagos = new DataGridView();
            txtMetodo = new TextBox();
            lblContrataciones = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPagos).BeginInit();
            SuspendLayout();
            // 
            // cmbContratacion
            // 
            cmbContratacion.FormattingEnabled = true;
            cmbContratacion.Location = new Point(33, 35);
            cmbContratacion.Name = "cmbContratacion";
            cmbContratacion.Size = new Size(151, 28);
            cmbContratacion.TabIndex = 0;
            cmbContratacion.SelectedIndexChanged += cmbContratacion_SelectedIndexChanged;
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Location = new Point(12, 76);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(50, 20);
            lblSaldo.TabIndex = 1;
            lblSaldo.Text = "label1";
            // 
            // lblImporte
            // 
            lblImporte.AutoSize = true;
            lblImporte.Location = new Point(12, 113);
            lblImporte.Name = "lblImporte";
            lblImporte.Size = new Size(172, 20);
            lblImporte.TabIndex = 2;
            lblImporte.Text = "Ingrese importe a pagar:";
            // 
            // txtImporte
            // 
            txtImporte.Location = new Point(27, 136);
            txtImporte.Name = "txtImporte";
            txtImporte.Size = new Size(151, 27);
            txtImporte.TabIndex = 1;
            // 
            // lblMetodoDePago
            // 
            lblMetodoDePago.AutoSize = true;
            lblMetodoDePago.Location = new Point(12, 166);
            lblMetodoDePago.Name = "lblMetodoDePago";
            lblMetodoDePago.Size = new Size(125, 20);
            lblMetodoDePago.TabIndex = 5;
            lblMetodoDePago.Text = "Metodo de pago:";
            // 
            // btnRegistrarPago
            // 
            btnRegistrarPago.Location = new Point(317, 187);
            btnRegistrarPago.Name = "btnRegistrarPago";
            btnRegistrarPago.Size = new Size(126, 29);
            btnRegistrarPago.TabIndex = 6;
            btnRegistrarPago.Text = "Registrar pago";
            btnRegistrarPago.UseVisualStyleBackColor = true;
            btnRegistrarPago.Click += btnRegistrarPago_Click;
            // 
            // dgvPagos
            // 
            dgvPagos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPagos.Location = new Point(12, 250);
            dgvPagos.Name = "dgvPagos";
            dgvPagos.RowHeadersWidth = 51;
            dgvPagos.Size = new Size(776, 188);
            dgvPagos.TabIndex = 7;
            // 
            // txtMetodo
            // 
            txtMetodo.Location = new Point(27, 189);
            txtMetodo.Name = "txtMetodo";
            txtMetodo.Size = new Size(125, 27);
            txtMetodo.TabIndex = 2;
            // 
            // lblContrataciones
            // 
            lblContrataciones.AutoSize = true;
            lblContrataciones.Location = new Point(12, 12);
            lblContrataciones.Name = "lblContrataciones";
            lblContrataciones.Size = new Size(111, 20);
            lblContrataciones.TabIndex = 8;
            lblContrataciones.Text = "Contrataciones:";
            // 
            // FormPago
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblContrataciones);
            Controls.Add(txtMetodo);
            Controls.Add(dgvPagos);
            Controls.Add(btnRegistrarPago);
            Controls.Add(lblMetodoDePago);
            Controls.Add(txtImporte);
            Controls.Add(lblImporte);
            Controls.Add(lblSaldo);
            Controls.Add(cmbContratacion);
            MaximizeBox = false;
            Name = "FormPago";
            Text = "FormPago";
            WindowState = FormWindowState.Maximized;
            Load += FormPago_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPagos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbContratacion;
        private Label lblSaldo;
        private Label lblImporte;
        private TextBox txtImporte;
        private Label lblMetodoDePago;
        private Button btnRegistrarPago;
        private DataGridView dgvPagos;
        private TextBox txtMetodo;
        private Label lblContrataciones;
    }
}