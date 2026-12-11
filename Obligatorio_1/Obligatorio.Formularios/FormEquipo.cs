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
    public partial class FormEquipo : Form
    {
        private int idEquipoSeleccionado = 0;
        public FormEquipo()
        {
            InitializeComponent();
        }

        private void FormEquipo_Load(object sender, EventArgs e)
        {
            try
            {
                DepositoLOGICA depLogica = new DepositoLOGICA();
                cbDeposito.DataSource = depLogica.ObtenerTodos();
                cbDeposito.DisplayMember = "Nombre";
                cbDeposito.ValueMember = "IdDeposito";

                TipoEquipamientoLOGICA tipoLogica = new TipoEquipamientoLOGICA();
                cbTipoEquipamiento.DataSource = tipoLogica.ObtenerTodos();
                cbTipoEquipamiento.DisplayMember = "Nombre";
                cbTipoEquipamiento.ValueMember = "IdTipoEquipamiento";

                cbEstado.DataSource = Enum.GetValues(typeof(EstadoEquipo));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la pantalla: " + ex.Message);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Equipo equipo = new Equipo();
                equipo.Codigo = txtCodigo.Text;
                equipo.Observacion = txtObservacion.Text;
                equipo.FechaAdquisicion = dtpFecha.Value;
                equipo.IdDeposito = Convert.ToInt32(cbDeposito.SelectedValue);
                equipo.IdTipoEquipamiento = Convert.ToInt32(cbTipoEquipamiento.SelectedValue);
                equipo.Estado = (EstadoEquipo)cbEstado.SelectedItem;

                EquipoLOGICA logica = new EquipoLOGICA();

                if (idEquipoSeleccionado == 0)
                {
                    logica.Guardar(equipo);
                    MessageBox.Show("Equipo guardado con éxito.");
                }
                else
                {
                    equipo.IdEquipo = idEquipoSeleccionado;
                    logica.Modificar(equipo);
                    MessageBox.Show("Equipo modificado con éxito.");

                    idEquipoSeleccionado = 0;
                }

                btnListar_Click(null, null);
                txtCodigo.Clear();
                txtObservacion.Clear();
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
                EquipoLOGICA logica = new EquipoLOGICA();
                List<Equipo> lista = logica.ObtenerTodos();

                dgvEquipos.DataSource = lista;

                if (dgvEquipos.Columns["IdEquipo"] != null) dgvEquipos.Columns["IdEquipo"].Visible = false;
                if (dgvEquipos.Columns["IdDeposito"] != null) dgvEquipos.Columns["IdDeposito"].Visible = false;
                if (dgvEquipos.Columns["IdTipoEquipamiento"] != null) dgvEquipos.Columns["IdTipoEquipamiento"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar: " + ex.Message);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvEquipos.CurrentRow != null)
            {
                DataGridViewRow fila = dgvEquipos.CurrentRow;
                idEquipoSeleccionado = Convert.ToInt32(fila.Cells["IdEquipo"].Value);
                txtCodigo.Text = fila.Cells["Codigo"].Value.ToString();
                txtObservacion.Text = fila.Cells["Observacion"].Value?.ToString() ?? "";
                dtpFecha.Value = Convert.ToDateTime(fila.Cells["FechaAdquisicion"].Value);
                cbDeposito.SelectedValue = Convert.ToInt32(fila.Cells["IdDeposito"].Value);
                cbTipoEquipamiento.SelectedValue = Convert.ToInt32(fila.Cells["IdTipoEquipamiento"].Value);
                string estadoString = fila.Cells["Estado"].Value.ToString();
                cbEstado.SelectedItem = (EstadoEquipo)Enum.Parse(typeof(EstadoEquipo), estadoString);

                MessageBox.Show("Equipo cargado. Modifique los datos y presione Guardar.");
            }
            else
            {
                MessageBox.Show("Por favor, seleccione un equipo de la grilla primero.");
            }
        }
    }
}
