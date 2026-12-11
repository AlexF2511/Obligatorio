namespace Obligatorio.Formularios
{
    partial class FormReportes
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
            cmbReportes = new ComboBox();
            lblReportes = new Label();
            btnGenerar = new Button();
            dgvReportes = new DataGridView();
            lblDesde = new Label();
            dtpFechaInicioReporte = new DateTimePicker();
            dtpFechaFinReporte = new DateTimePicker();
            lblHasta = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvReportes).BeginInit();
            SuspendLayout();
            // 
            // cmbReportes
            // 
            cmbReportes.FormattingEnabled = true;
            cmbReportes.Location = new Point(31, 34);
            cmbReportes.Name = "cmbReportes";
            cmbReportes.Size = new Size(251, 28);
            cmbReportes.TabIndex = 0;
            // 
            // lblReportes
            // 
            lblReportes.AutoSize = true;
            lblReportes.Location = new Point(12, 11);
            lblReportes.Name = "lblReportes";
            lblReportes.Size = new Size(71, 20);
            lblReportes.TabIndex = 1;
            lblReportes.Text = "Reportes:";
            // 
            // btnGenerar
            // 
            btnGenerar.Location = new Point(31, 99);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(132, 29);
            btnGenerar.TabIndex = 1;
            btnGenerar.Text = "Generar reporte";
            btnGenerar.UseVisualStyleBackColor = true;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // dgvReportes
            // 
            dgvReportes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReportes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReportes.Location = new Point(12, 207);
            dgvReportes.Name = "dgvReportes";
            dgvReportes.RowHeadersWidth = 51;
            dgvReportes.Size = new Size(776, 231);
            dgvReportes.TabIndex = 2;
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Location = new Point(474, 11);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(54, 20);
            lblDesde.TabIndex = 1;
            lblDesde.Text = "Desde:";
            // 
            // dtpFechaInicioReporte
            // 
            dtpFechaInicioReporte.Location = new Point(497, 35);
            dtpFechaInicioReporte.Name = "dtpFechaInicioReporte";
            dtpFechaInicioReporte.Size = new Size(291, 27);
            dtpFechaInicioReporte.TabIndex = 3;
            // 
            // dtpFechaFinReporte
            // 
            dtpFechaFinReporte.Location = new Point(497, 89);
            dtpFechaFinReporte.Name = "dtpFechaFinReporte";
            dtpFechaFinReporte.Size = new Size(291, 27);
            dtpFechaFinReporte.TabIndex = 5;
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Location = new Point(474, 65);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(50, 20);
            lblHasta.TabIndex = 2;
            lblHasta.Text = "Hasta:";
            // 
            // FormReportes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dtpFechaFinReporte);
            Controls.Add(lblHasta);
            Controls.Add(dtpFechaInicioReporte);
            Controls.Add(lblDesde);
            Controls.Add(dgvReportes);
            Controls.Add(btnGenerar);
            Controls.Add(lblReportes);
            Controls.Add(cmbReportes);
            MaximizeBox = false;
            Name = "FormReportes";
            Text = "FormReportes";
            WindowState = FormWindowState.Maximized;
            Load += FormReportes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReportes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbReportes;
        private Label lblReportes;
        private Button btnGenerar;
        private DataGridView dgvReportes;
        private Label lblDesde;
        private DateTimePicker dtpFechaInicioReporte;
        private DateTimePicker dtpFechaFinReporte;
        private Label lblHasta;
    }
}