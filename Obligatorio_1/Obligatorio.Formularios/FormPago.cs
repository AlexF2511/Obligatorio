using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Obligatorio.Entities;
using Obligatorio.Logica;

namespace Obligatorio.Formularios
{
    public partial class FormPago : Form
    {
        public FormPago()
        {
            InitializeComponent();
        }

        private void FormPago_Load(object sender, EventArgs e)
        {
            CargarContrataciones();
        }

        private void CargarContrataciones()
        {
            try
            {
                ContratacionLOGICA logica = new ContratacionLOGICA();
                cmbContratacion.DataSource = logica.ObtenerTodos();

                cmbContratacion.DisplayMember = "IdContratacion";
                cmbContratacion.ValueMember = "IdContratacion";

                cmbContratacion_SelectedIndexChanged(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnRegistrarPago_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbContratacion.SelectedItem == null) return;

                Contratacion contratoSeleccionado = (Contratacion)cmbContratacion.SelectedItem;

                Pago nuevoPago = new Pago();
                nuevoPago.IdContratacion = contratoSeleccionado.IdContratacion;
                nuevoPago.Fecha = DateTime.Now;
                nuevoPago.Importe = Convert.ToDecimal(txtImporte.Text);
                nuevoPago.Metodo = txtMetodo.Text;
                nuevoPago.Observacion = "Pago registrado desde UI";

                PagoLOGICA logica = new PagoLOGICA();
                logica.RegistrarPago(nuevoPago);

                MessageBox.Show("¡Pago registrado con éxito!");

                cmbContratacion_SelectedIndexChanged(null, null);
                txtImporte.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atencion");
            }
        }

        private void cmbContratacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbContratacion.SelectedItem == null) return;

            try
            {
                Contratacion contratoSeleccionado = (Contratacion)cmbContratacion.SelectedItem;
                int idContratacion = contratoSeleccionado.IdContratacion;

                PagoLOGICA logica = new PagoLOGICA();

                decimal saldo = logica.CalcularSaldoPendiente(idContratacion);
                lblSaldo.Text = $"Saldo Pendiente: ${saldo}";

                dgvPagos.DataSource = logica.ObtenerPagosPorContratacion(idContratacion);
                if (dgvPagos.Columns["IdContratacion"] != null) dgvPagos.Columns["IdContratacion"].Visible = false;
                if (dgvPagos.Columns["IdPago"] != null) dgvPagos.Columns["IdPago"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular saldo: " + ex.Message);
            }
        }
    }
}
