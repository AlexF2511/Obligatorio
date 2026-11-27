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
                if (cbDeposito.SelectedValue == null || cbTipoEquipamiento.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar un depósito y un tipo de equipo.");
                    return;
                }

                Equipo nuevoEquipo = new Equipo();
                nuevoEquipo.Codigo = txtCodigo.Text;
                nuevoEquipo.Observacion = txtObservacion.Text;
                nuevoEquipo.FechaAdquisicion = dtpFecha.Value;

                nuevoEquipo.IdDeposito = Convert.ToInt32(cbDeposito.SelectedValue);
                nuevoEquipo.IdTipoEquipamiento = Convert.ToInt32(cbTipoEquipamiento.SelectedValue);

                nuevoEquipo.Estado = (EstadoEquipo)cbEstado.SelectedItem;


                EquipoLOGICA logica = new EquipoLOGICA();
                logica.Guardar(nuevoEquipo);

                MessageBox.Show("Equipo guardado con éxito.");
                txtCodigo.Clear();
                txtObservacion.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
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
    }
}
