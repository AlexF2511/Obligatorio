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
            btnEquipamientos.Location = new Point(12, 152);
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
            btnDepositos.Location = new Point(12, 81);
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
            btnSalir.Location = new Point(12, 492);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(174, 46);
            btnSalir.TabIndex = 3;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnClientes);
            panel1.Controls.Add(btnDepositos);
            panel1.Controls.Add(btnSalir);
            panel1.Controls.Add(btnEquipamientos);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 550);
            panel1.TabIndex = 5;
            // 
            // FormMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(840, 550);
            Controls.Add(panel1);
            IsMdiContainer = true;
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
    }
}