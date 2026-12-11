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
    public partial class FormSolicitud : Form
    {
        private List<DetalleSolicitud> listaTemporalDetalles = new List<DetalleSolicitud>();

        public FormSolicitud()
        {
            InitializeComponent();
        }

        private void FormSolicitud_Load(object sender, EventArgs e)
        {
            try
            {
                ClienteLOGICA clienteLogica = new ClienteLOGICA();
                cmbCliente.DataSource = clienteLogica.ObtenerTodos();
                cmbCliente.DisplayMember = "Nombre";
                cmbCliente.ValueMember = "IdCliente";

                TipoEquipamientoLOGICA equipoLogica = new TipoEquipamientoLOGICA();
                cmbTipoEquipo.DataSource = equipoLogica.ObtenerTodos();
                cmbTipoEquipo.DisplayMember = "Nombre";
                cmbTipoEquipo.ValueMember = "IdTipoEquipamiento";

                EventoLOGICA eventoLogica = new EventoLOGICA();
                cmbEvento.DataSource = eventoLogica.ObtenerTodos();
                cmbEvento.DisplayMember = "Ubicacion";
                cmbEvento.ValueMember = "IdEvento";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar: " + ex.Message);
            }
        }

        private void btnAgregarDetalle_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbTipoEquipo.SelectedValue == null || string.IsNullOrWhiteSpace(txtCantidad.Text))
                {
                    MessageBox.Show("Seleccione un equipo y escriba una cantidad.");
                    return;
                }

                int cantidad = Convert.ToInt32(txtCantidad.Text);
                if (cantidad <= 0) throw new Exception("La cantidad debe ser mayor a 0.");

                DetalleSolicitud detalle = new DetalleSolicitud();
                detalle.IdTipoEquipamiento = Convert.ToInt32(cmbTipoEquipo.SelectedValue);
                detalle.Cantidad = cantidad;
                detalle.NombreTipoEquipamiento = cmbTipoEquipo.Text;

                listaTemporalDetalles.Add(detalle);

                dgvDetallesTemporales.DataSource = null;
                dgvDetallesTemporales.DataSource = listaTemporalDetalles;

                if (dgvDetallesTemporales.Columns["IdDetalleSolicitud"] != null) dgvDetallesTemporales.Columns["IdDetalleSolicitud"].Visible = false;
                if (dgvDetallesTemporales.Columns["IdSolicitud"] != null) dgvDetallesTemporales.Columns["IdSolicitud"].Visible = false;
                if (dgvDetallesTemporales.Columns["IdTipoEquipamiento"] != null) dgvDetallesTemporales.Columns["IdTipoEquipamiento"].Visible = false;

                txtCantidad.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnGuardarSolicitud_Click(object sender, EventArgs e)
        {
            try
            {
                if (listaTemporalDetalles.Count == 0)
                {
                    MessageBox.Show("Debe agregar al menos un equipo a la lista.");
                    return;
                }

                Solicitud nueva = new Solicitud();
                nueva.Fecha = dtpFecha.Value;
                nueva.Observacion = txtObservacion.Text;
                nueva.IdCliente = Convert.ToInt32(cmbCliente.SelectedValue);
                nueva.IdEvento = Convert.ToInt32(cmbEvento.SelectedValue);

                nueva.Detalles = listaTemporalDetalles;

                SolicitudLOGICA logica = new SolicitudLOGICA();
                logica.RegistrarSolicitud(nueva);

                MessageBox.Show("¡Solicitud guardada con éxito!");

                listaTemporalDetalles.Clear();
                dgvDetallesTemporales.DataSource = null;
                txtObservacion.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void btnListarSolicitudes_Click(object sender, EventArgs e)
        {
            try
            {
                SolicitudLOGICA logica = new SolicitudLOGICA();
                dgvSolicitudes.DataSource = logica.ObtenerTodos();

                if (dgvSolicitudes.Columns["IdSolicitud"] != null) dgvSolicitudes.Columns["IdSolicitud"].Visible = false;
                if (dgvSolicitudes.Columns["IdCliente"] != null) dgvSolicitudes.Columns["IdCliente"].Visible = false;
                if (dgvSolicitudes.Columns["IdEvento"] != null) dgvSolicitudes.Columns["IdEvento"].Visible = false;
                if (dgvSolicitudes.Columns["Detalles"] != null) dgvSolicitudes.Columns["Detalles"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar: " + ex.Message);
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (dgvSolicitudes.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una solicitud de la grilla de abajo.");
                return;
            }

            try
            {
                int idSolicitud = Convert.ToInt32(dgvSolicitudes.CurrentRow.Cells["IdSolicitud"].Value);

                SolicitudLOGICA logica = new SolicitudLOGICA();
                logica.AceptarSolicitud(idSolicitud);

                MessageBox.Show("Solicitud Aceptada. Stock verificado correctamente.");
                btnListarSolicitudes_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se puede Aceptar");
            }
        }

        private void btnRechazar_Click(object sender, EventArgs e)
        {
            if (dgvSolicitudes.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una solicitud de la grilla de abajo.");
                return;
            }

            try
            {
                int idSolicitud = Convert.ToInt32(dgvSolicitudes.CurrentRow.Cells["IdSolicitud"].Value);

                string motivo = Microsoft.VisualBasic.Interaction.InputBox("Ingrese el motivo del rechazo:", "Rechazar Solicitud", "Sin stock");

                SolicitudLOGICA logica = new SolicitudLOGICA();
                logica.RechazarSolicitud(idSolicitud, motivo);

                MessageBox.Show("Solicitud Rechazada.");
                btnListarSolicitudes_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al rechazar: " + ex.Message);
            }
        }
    }
}
