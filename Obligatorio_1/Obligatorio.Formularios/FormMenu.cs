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
            FormCliente ventanaAbierta = Application.OpenForms.OfType<FormCliente>().FirstOrDefault();

            if (ventanaAbierta != null)
            {
                ventanaAbierta.BringToFront();
            }
            else
            {
                FormCliente ventanaCliente = new FormCliente();
                ventanaCliente.MdiParent = this;
                ventanaCliente.Show();
            }
        }

        private void btnDepositos_Click(object sender, EventArgs e)
        {
            FormDeposito ventanaAbierta = Application.OpenForms.OfType<FormDeposito>().FirstOrDefault();

            if (ventanaAbierta != null)
            {
                ventanaAbierta.BringToFront();
            }
            else
            {
                FormDeposito ventanaDeposito = new FormDeposito();
                ventanaDeposito.MdiParent = this;
                ventanaDeposito.Show();
            }
        }

        private void btnEquipamientos_Click(object sender, EventArgs e)
        {
            FormEquipo ventanaAbierta = Application.OpenForms.OfType<FormEquipo>().FirstOrDefault();

            if (ventanaAbierta != null)
            {
                ventanaAbierta.BringToFront();
            }
            else
            {
                FormEquipo ventanaEquipo = new FormEquipo();
                ventanaEquipo.MdiParent = this;
                ventanaEquipo.Show();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnEventos_Click(object sender, EventArgs e)
        {
            FormEvento ventanaAbierta = Application.OpenForms.OfType<FormEvento>().FirstOrDefault();

            if (ventanaAbierta != null)
            {
                ventanaAbierta.BringToFront();
            }
            else
            {
                FormEvento ventana = new FormEvento();
                ventana.MdiParent = this;
                ventana.Show();
            }
        }

        private void btnSolicitudes_Click(object sender, EventArgs e)
        {
            FormSolicitud ventanaAbierta = Application.OpenForms.OfType<FormSolicitud>().FirstOrDefault();

            if (ventanaAbierta != null)
            {
                ventanaAbierta.BringToFront();
            }
            else
            {
                FormSolicitud nuevaVentana = new FormSolicitud();
                nuevaVentana.MdiParent = this;
                nuevaVentana.Show();
            }
        }

        private void btnContrataciones_Click(object sender, EventArgs e)
        {
            FormContratacion ventanaAbierta = Application.OpenForms.OfType<FormContratacion>().FirstOrDefault();

            if (ventanaAbierta != null)
            {
                ventanaAbierta.BringToFront();
            }
            else
            {
                FormContratacion nuevaVentana = new FormContratacion();
                nuevaVentana.MdiParent = this;
                nuevaVentana.Show();
            }
        }

        private void btnPagos_Click(object sender, EventArgs e)
        {
            FormPago ventanaAbierta = Application.OpenForms.OfType<FormPago>().FirstOrDefault();

            if (ventanaAbierta != null)
            {
                ventanaAbierta.BringToFront();
            }
            else
            {
                FormPago nuevaVentana = new FormPago();
                nuevaVentana.MdiParent = this;
                nuevaVentana.Show();
            }
        }

        private void btnDevoluciones_Click(object sender, EventArgs e)
        {
            FormDevolucion ventanaAbierta = Application.OpenForms.OfType<FormDevolucion>().FirstOrDefault();

            if (ventanaAbierta != null)
            {
                ventanaAbierta.BringToFront();
            }
            else
            {
                FormDevolucion nuevaVentana = new FormDevolucion();
                nuevaVentana.MdiParent = this;
                nuevaVentana.Show();
            }
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            FormReportes ventanaAbierta = Application.OpenForms.OfType<FormReportes>().FirstOrDefault();

            if (ventanaAbierta != null)
            {
                ventanaAbierta.BringToFront();
            }
            else
            {
                FormReportes nuevaVentana = new FormReportes();
                nuevaVentana.MdiParent = this;
                nuevaVentana.Show();
            }
        }
    }
}
