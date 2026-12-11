using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Obligatorio.Logica;

namespace Obligatorio.Formularios
{
    public partial class FormReportes : Form
    {
        public FormReportes()
        {
            InitializeComponent();
        }

        private void FormReportes_Load(object sender, EventArgs e)
        {
            cmbReportes.Items.Add("1. Equipamiento más alquilado");
            cmbReportes.Items.Add("2. Contrataciones por cliente");
            cmbReportes.Items.Add("3. Estado de cuentas por cobrar");
            cmbReportes.Items.Add("4. Incidencias en devoluciones");
            cmbReportes.Items.Add("5. Disponibilidad de equipos por fecha");
            cmbReportes.SelectedIndex = 0;
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                ReporteLOGICA logica = new ReporteLOGICA();
                DataTable resultado = null;

                switch (cmbReportes.SelectedIndex)
                {
                    case 0:
                        resultado = logica.ObtenerEquiposMasAlquilados();
                        break;
                    case 1:
                        resultado = logica.ObtenerContratacionesPorCliente();
                        break;
                    case 2:
                        resultado = logica.ObtenerEstadoCuentas();
                        break;
                    case 3:
                        resultado = logica.ObtenerIncidenciasDevoluciones();
                        break;
                    case 4:
                        DateTime inicio = dtpFechaInicioReporte.Value;
                        DateTime fin = dtpFechaFinReporte.Value;

                        if (inicio > fin)
                        {
                            MessageBox.Show("La fecha de inicio no puede ser mayor a la de fin.");
                            return;
                        }

                        resultado = logica.ObtenerDisponibilidadEquipos(inicio, fin);
                        break;
                }
                dgvReportes.DataSource = resultado;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar reporte: " + ex.Message);
            }
        }
    }
}
