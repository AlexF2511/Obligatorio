using System;
using System.Windows.Forms;
using Obligatorio.Entities;
using Obligatorio.Logica;
using Obligatorio.Logica.Interfaces;

namespace Obligatorio.Formularios
{
    public partial class FormCliente : Form
    {
        private int idClienteSeleccionado = 0;
        public FormCliente()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Cliente cliente = new Cliente();
                cliente.Nombre = txtNombre.Text;
                cliente.Documento = txtDocumento.Text;
                cliente.Telefono = txtTelefono.Text;
                cliente.Email = txtEmail.Text;
                cliente.Direccion = txtDireccion.Text;
                cliente.IdTipoCliente = 1;
                cliente.Activo = true;

                IClienteLOGICA logica = new ClienteLOGICA();

                if (idClienteSeleccionado == 0)
                {
                    logica.Guardar(cliente);
                    MessageBox.Show("Cliente guardado con éxito.");
                }
                else
                {
                    cliente.IdCliente = idClienteSeleccionado;
                    logica.Modificar(cliente);
                    MessageBox.Show("Cliente modificado con éxito.");
                    idClienteSeleccionado = 0;
                }

                btnListar_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            try
            {
                IClienteLOGICA logica = new ClienteLOGICA();
                List<Cliente> listaClientes = logica.ObtenerTodos();
                dgvClientes.DataSource = listaClientes;

                dgvClientes.Columns["IdCliente"].Visible = false;
                dgvClientes.Columns["IdTipoCliente"].Visible = false;
                dgvClientes.Columns["TipoCliente"].Visible = false;
                dgvClientes.Columns["Activo"].Visible = false;

                dgvClientes.Columns["Nombre"].HeaderText = "Nombre Completo";
                dgvClientes.Columns["Documento"].HeaderText = "Documento / RUT";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar: " + ex.Message);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow != null)
            {
                DataGridViewRow fila = dgvClientes.CurrentRow;
                idClienteSeleccionado = Convert.ToInt32(fila.Cells["IdCliente"].Value);

                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtDocumento.Text = fila.Cells["Documento"].Value.ToString();
                txtTelefono.Text = fila.Cells["Telefono"].Value.ToString();
                txtEmail.Text = fila.Cells["Email"].Value.ToString();
                txtDireccion.Text = fila.Cells["Direccion"].Value.ToString();
                MessageBox.Show("Cliente cargado. Modifique los datos y presione Guardar.");
            }
            else
            {
                MessageBox.Show("Por favor, haga clic en un cliente de la grilla primero.");
            }
        }
    }
}
