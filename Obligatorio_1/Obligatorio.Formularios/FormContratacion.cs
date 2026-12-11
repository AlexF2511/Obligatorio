using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Obligatorio.Entities;
using Obligatorio.Entities.Enumerados;
using Obligatorio.Logica;

namespace Obligatorio.Formularios
{
    public partial class FormContratacion : Form
    {
        public FormContratacion()
        {
            InitializeComponent();
        }

        private void FormContratacion_Load(object sender, EventArgs e)
        {
            CargarSolicitudesAceptadas();
        }

        private void CargarSolicitudesAceptadas()
        {
            try
            {
                SolicitudLOGICA logica = new SolicitudLOGICA();
                List<Solicitud> todas = logica.ObtenerTodos();

                var aceptadas = todas.Where(s => s.EstadoSolicitud == EstadoSolicitud.Aceptada).ToList();

                dgvSolicitudesAceptadas.DataSource = aceptadas;


                if (dgvSolicitudesAceptadas.Columns["IdSolicitud"] != null) dgvSolicitudesAceptadas.Columns["IdSolicitud"].Visible = false;
                if (dgvSolicitudesAceptadas.Columns["IdCliente"] != null) dgvSolicitudesAceptadas.Columns["IdCliente"].Visible = false;
                if (dgvSolicitudesAceptadas.Columns["IdEvento"] != null) dgvSolicitudesAceptadas.Columns["IdEvento"].Visible = false;
                if (dgvSolicitudesAceptadas.Columns["Detalles"] != null) dgvSolicitudesAceptadas.Columns["Detalles"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar solicitudes: " + ex.Message);
            }
        }

        private void btnGenerarContratacion_Click(object sender, EventArgs e)
        {
            if (dgvSolicitudesAceptadas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una solicitud aceptada de la grilla superior.");
                return;
            }

            try
            {
                int idSolicitud = Convert.ToInt32(dgvSolicitudesAceptadas.CurrentRow.Cells["IdSolicitud"].Value);

                DateTime fechaInicio = dtpFechaInicio.Value;
                DateTime fechaFin = dtpFechaFin.Value;

                if (fechaInicio >= fechaFin)
                {
                    MessageBox.Show("La fecha de fin debe ser mayor a la de inicio.");
                    return;
                }
                ContratacionLOGICA logica = new ContratacionLOGICA();
                logica.GenerarContratacion(idSolicitud, fechaInicio, fechaFin);

                MessageBox.Show("¡Contratación generada con éxito! Se calcularon los importes.");

                CargarSolicitudesAceptadas();
                btnListarContrataciones_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar: " + ex.Message, "Atención");
            }
        }

        private void btnListarContrataciones_Click(object sender, EventArgs e)
        {
            try
            {
                ContratacionLOGICA logica = new ContratacionLOGICA();
                dgvContrataciones.DataSource = logica.ObtenerTodos();

                if (dgvContrataciones.Columns["IdContratacion"] != null) dgvContrataciones.Columns["IdContratacion"].Visible = false;
                if (dgvContrataciones.Columns["IdSolicitud"] != null) dgvContrataciones.Columns["IdSolicitud"].Visible = false;
                if (dgvContrataciones.Columns["Detalles"] != null) dgvContrataciones.Columns["Detalles"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar contrataciones: " + ex.Message);
            }
        }
    }
}
