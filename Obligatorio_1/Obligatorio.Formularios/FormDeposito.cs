using Obligatorio.Logica.Interfaces;
using Obligatorio.Logica;
using Obligatorio.Entities;

namespace Obligatorio.Formularios
{
    public partial class FormDeposito : Form
    {
        public FormDeposito()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Deposito nuevo = new Deposito();
                nuevo.Nombre = txtNombre.Text;
                nuevo.Direccion = txtDireccion.Text;
                nuevo.Descripcion = txtDescripcion.Text;

                IDepositoLOGICA logica = new DepositoLOGICA();
                logica.Guardar(nuevo);

                MessageBox.Show("Depósito guardado con éxito.");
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
                IDepositoLOGICA logica = new DepositoLOGICA();
                List<Deposito> lista = logica.ObtenerTodos();

                dgvDepositos.DataSource = lista;

                dgvDepositos.Columns["IdDeposito"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
