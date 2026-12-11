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
    public partial class FormEvento : Form
    {
        public FormEvento()
        {
            InitializeComponent();
        }

        private void FormEvento_Load(object sender, EventArgs e)
        {
            try
            {
                ClienteLOGICA clienteLogica = new ClienteLOGICA();
                cmbCliente.DataSource = clienteLogica.ObtenerTodos();
                cmbCliente.DisplayMember = "Nombre";
                cmbCliente.ValueMember = "IdCliente";

                TipoEventoLOGICA tipoLogica = new TipoEventoLOGICA();
                cmbTipoEvento.DataSource = tipoLogica.ObtenerTodos();
                cmbTipoEvento.DisplayMember = "Nombre";
                cmbTipoEvento.ValueMember = "IdTipoEvento";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbCliente.SelectedValue == null || cmbTipoEvento.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar un cliente y un tipo de evento.");
                    return;
                }

                Evento nuevo = new Evento();
                nuevo.Fecha = dtpFecha.Value;
                nuevo.HoraInicio = dtpHoraInicio.Value;
                nuevo.HoraFin = dtpHoraFin.Value;
                nuevo.Ubicacion = txtUbicacion.Text;
                nuevo.CantAsist = Convert.ToInt32(txtCantAsist.Text);
                nuevo.IdCliente = Convert.ToInt32(cmbCliente.SelectedValue);
                nuevo.IdTipoEvento = Convert.ToInt32(cmbTipoEvento.SelectedValue);

                EventoLOGICA logica = new EventoLOGICA();
                logica.Guardar(nuevo);

                MessageBox.Show("Evento guardado con exito.");
                txtUbicacion.Clear();
                txtCantAsist.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            try
            {
                EventoLOGICA logica = new EventoLOGICA();
                List<Evento> lista = logica.ObtenerTodos();

                dgvEventos.DataSource = lista;
                if (dgvEventos.Columns["IdEvento"] != null) dgvEventos.Columns["IdEvento"].Visible = false;
                if (dgvEventos.Columns["IdCliente"] != null) dgvEventos.Columns["IdCliente"].Visible = false;
                if (dgvEventos.Columns["IdTipoEvento"] != null) dgvEventos.Columns["IdTipoEvento"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar: " + ex.Message);
            }
        }
    }
}
