using Obligatorio.Entities;

namespace Obligatorio.Logica.Interfaces
{
    public interface IClienteLOGICA
    {
        void Guardar(Cliente cliente);
        List<Cliente> ObtenerTodos();
        void Modificar(Cliente cliente);
        void Desactivar(int idCliente);
        Cliente ObtenerPorId(int idCliente);
    }
}
