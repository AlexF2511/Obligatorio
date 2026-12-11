namespace Obligatorio.Formularios
{
    partial class FormMenu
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
            btnClientes = new Button();
            btnEquipamientos = new Button();
            btnDepositos = new Button();
            btnSalir = new Button();
            panel1 = new Panel();
            btnDevoluciones = new Button();
            btnPagos = new Button();
            btnContrataciones = new Button();
            btnSolicitudes = new Button();
            btnEventos = new Button();
            btnReportes = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnClientes
            // 
            btnClientes.Font = new Font("Segoe UI", 12F);
            btnClientes.Location = new Point(12, 12);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(174, 47);
            btnClientes.TabIndex = 0;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = true;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnEquipamientos
            // 
            btnEquipamientos.Font = new Font("Segoe UI", 12F);
            btnEquipamientos.ForeColor = SystemColors.ControlText;
            btnEquipamientos.Location = new Point(12, 118);
            btnEquipamientos.Name = "btnEquipamientos";
            btnEquipamientos.Size = new Size(174, 47);
            btnEquipamientos.TabIndex = 2;
            btnEquipamientos.Text = "Equipos";
            btnEquipamientos.UseVisualStyleBackColor = true;
            btnEquipamientos.Click += btnEquipamientos_Click;
            // 
            // btnDepositos
            // 
            btnDepositos.Font = new Font("Segoe UI", 12F);
            btnDepositos.Location = new Point(12, 65);
            btnDepositos.Name = "btnDepositos";
            btnDepositos.Size = new Size(174, 47);
            btnDepositos.TabIndex = 1;
            btnDepositos.Text = "Depositos";
            btnDepositos.UseVisualStyleBackColor = true;
            btnDepositos.Click += btnDepositos_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = SystemColors.ControlLightLight;
            btnSalir.Font = new Font("Segoe UI", 12F);
            btnSalir.Location = new Point(12, 509);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(174, 46);
            btnSalir.TabIndex = 9;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnReportes);
            panel1.Controls.Add(btnDevoluciones);
            panel1.Controls.Add(btnPagos);
            panel1.Controls.Add(btnContrataciones);
            panel1.Controls.Add(btnSolicitudes);
            panel1.Controls.Add(btnEventos);
            panel1.Controls.Add(btnClientes);
            panel1.Controls.Add(btnDepositos);
            panel1.Controls.Add(btnSalir);
            panel1.Controls.Add(btnEquipamientos);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 567);
            panel1.TabIndex = 5;
            // 
            // btnDevoluciones
            // 
            btnDevoluciones.Font = new Font("Segoe UI", 12F);
            btnDevoluciones.ForeColor = SystemColors.ControlText;
            btnDevoluciones.Location = new Point(12, 383);
            btnDevoluciones.Name = "btnDevoluciones";
            btnDevoluciones.Size = new Size(174, 47);
            btnDevoluciones.TabIndex = 7;
            btnDevoluciones.Text = "Devoluciones";
            btnDevoluciones.UseVisualStyleBackColor = true;
            btnDevoluciones.Click += btnDevoluciones_Click;
            // 
            // btnPagos
            // 
            btnPagos.Font = new Font("Segoe UI", 12F);
            btnPagos.ForeColor = SystemColors.ControlText;
            btnPagos.Location = new Point(12, 330);
            btnPagos.Name = "btnPagos";
            btnPagos.Size = new Size(174, 47);
            btnPagos.TabIndex = 7;
            btnPagos.Text = "Pagos";
            btnPagos.UseVisualStyleBackColor = true;
            btnPagos.Click += btnPagos_Click;
            // 
            // btnContrataciones
            // 
            btnContrataciones.Font = new Font("Segoe UI", 12F);
            btnContrataciones.ForeColor = SystemColors.ControlText;
            btnContrataciones.Location = new Point(12, 277);
            btnContrataciones.Name = "btnContrataciones";
            btnContrataciones.Size = new Size(174, 47);
            btnContrataciones.TabIndex = 5;
            btnContrataciones.Text = "Contrataciones";
            btnContrataciones.UseVisualStyleBackColor = true;
            btnContrataciones.Click += btnContrataciones_Click;
            // 
            // btnSolicitudes
            // 
            btnSolicitudes.Font = new Font("Segoe UI", 12F);
            btnSolicitudes.ForeColor = SystemColors.ControlText;
            btnSolicitudes.Location = new Point(12, 224);
            btnSolicitudes.Name = "btnSolicitudes";
            btnSolicitudes.Size = new Size(174, 47);
            btnSolicitudes.TabIndex = 4;
            btnSolicitudes.Text = "Solicitudes";
            btnSolicitudes.UseVisualStyleBackColor = true;
            btnSolicitudes.Click += btnSolicitudes_Click;
            // 
            // btnEventos
            // 
            btnEventos.Font = new Font("Segoe UI", 12F);
            btnEventos.ForeColor = SystemColors.ControlText;
            btnEventos.Location = new Point(12, 171);
            btnEventos.Name = "btnEventos";
            btnEventos.Size = new Size(174, 47);
            btnEventos.TabIndex = 3;
            btnEventos.Text = "Eventos";
            btnEventos.UseVisualStyleBackColor = true;
            btnEventos.Click += btnEventos_Click;
            // 
            // btnReportes
            // 
            btnReportes.Font = new Font("Segoe UI", 12F);
            btnReportes.ForeColor = SystemColors.ControlText;
            btnReportes.Location = new Point(12, 436);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(174, 47);
            btnReportes.TabIndex = 8;
            btnReportes.Text = "Reportes";
            btnReportes.UseVisualStyleBackColor = true;
            btnReportes.Click += btnReportes_Click;
            // 
            // FormMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1003, 567);
            Controls.Add(panel1);
            IsMdiContainer = true;
            MaximizeBox = false;
            Name = "FormMenu";
            Text = "Main";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnClientes;
        private Button btnEquipamientos;
        private Button btnDepositos;
        private Button btnSalir;
        private Panel panel1;
        private Button btnEventos;
        private Button btnSolicitudes;
        private Button btnContrataciones;
        private Button btnPagos;
        private Button btnDevoluciones;
        private Button btnReportes;
    }
}