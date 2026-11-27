using Obligatorio.DAL;
using Obligatorio.DAL.Interfaces;
using Obligatorio.Entities;
using Obligatorio.Logica.Interfaces;

namespace Obligatorio.Logica
{
    public class ClienteLOGICA : IClienteLOGICA
    {
        private IClienteDAL _clienteDAL;

        public ClienteLOGICA()
        {
            _clienteDAL = new ClienteDAL();
        }

        public void Guardar(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.Nombre) || string.IsNullOrWhiteSpace(cliente.Documento))
            {
                throw new Exception("El Nombre y el Documento son obligatorios.");
            }

            if (cliente.IdCliente == 0)
            {
                // si es nuevo arranca activo
                cliente.Activo = true;
                _clienteDAL.Insertar(cliente);
            }
            else
            {
                _clienteDAL.Modificar(cliente);
            }
        }

        public List<Cliente> ObtenerTodos()
        {
            return _clienteDAL.ListarTodos();
        }

        public void Modificar(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.Nombre) || string.IsNullOrWhiteSpace(cliente.Documento))
            {
                throw new Exception("El Nombre y el Documento son obligatorios.");
            }
            _clienteDAL.Modificar(cliente);
        }

        public void Desactivar(int idCliente)
        {
            _clienteDAL.Desactivar(idCliente);
        }

        public Cliente ObtenerPorId(int idCliente)
        {
            return _clienteDAL.ObtenerPorId(idCliente);
        }
    }
}
