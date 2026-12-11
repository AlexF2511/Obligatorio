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
    public partial class FormDevolucion : Form
    {
        public FormDevolucion()
        {
            InitializeComponent();
        }

        private void FormDevolucion_Load(object sender, EventArgs e)
        {
            CargarContrataciones();
            CargarGrilla();
        }

        private void CargarContrataciones()
        {
            ContratacionLOGICA logica = new ContratacionLOGICA();
            cmbContratacion.DataSource = logica.ObtenerTodos();
            cmbContratacion.DisplayMember = "IdContratacion";
            cmbContratacion.ValueMember = "IdContratacion";
        }

        private void CargarGrilla()
        {
            DevolucionLOGICA logica = new DevolucionLOGICA();
            dgvDevoluciones.DataSource = logica.ObtenerTodos();

            if (dgvDevoluciones.Columns["IdDevolucion"] != null) dgvDevoluciones.Columns["IdDevolucion"].Visible = false;
            if (dgvDevoluciones.Columns["IdContratacion"] != null) dgvDevoluciones.Columns["IdContratacion"].Visible = false;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbContratacion.SelectedItem == null) return;

                Contratacion contratoSeleccionado = (Contratacion)cmbContratacion.SelectedItem;

                Devolucion nueva = new Devolucion();
                nueva.IdContratacion = contratoSeleccionado.IdContratacion;
                nueva.Fecha = dtpFecha.Value;
                nueva.Estado = txtEstado.Text;
                nueva.Ubicacion = txtUbicacion.Text;
                nueva.Observacion = "Registrado desde formulario";

                nueva.Danios = string.IsNullOrWhiteSpace(txtDanios.Text) ? null : txtDanios.Text;
                nueva.Faltantes = string.IsNullOrWhiteSpace(txtFaltantes.Text) ? null : txtFaltantes.Text;
                nueva.RequiereMantenimiento = chkMantenimiento.Checked;

                nueva.CargosAdicionales = string.IsNullOrWhiteSpace(txtCargos.Text) ? 0 : Convert.ToDecimal(txtCargos.Text);

                DevolucionLOGICA logica = new DevolucionLOGICA();
                logica.RegistrarDevolucion(nueva);

                MessageBox.Show("Devolucion registrada con exito");
                CargarGrilla();

                txtEstado.Clear(); txtUbicacion.Clear(); txtDanios.Clear();
                txtFaltantes.Clear(); txtCargos.Clear(); chkMantenimiento.Checked = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Atencion");
            }
        }
    }
}
