using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Obligatorio.Formularios
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            FormCliente ventanaCliente = new FormCliente();
            ventanaCliente.MdiParent = this;
            ventanaCliente.Show();
        }

        private void btnDepositos_Click(object sender, EventArgs e)
        {
            FormDeposito ventanaDeposito = new FormDeposito();
            ventanaDeposito.MdiParent = this;
            ventanaDeposito.Show();
        }

        private void btnEquipamientos_Click(object sender, EventArgs e)
        {
            FormEquipo ventanaEquipo = new FormEquipo();
            ventanaEquipo.MdiParent = this;
            ventanaEquipo.Show();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
