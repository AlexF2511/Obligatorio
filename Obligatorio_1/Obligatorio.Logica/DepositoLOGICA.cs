using Obligatorio.DAL;
using Obligatorio.DAL.Interfaces;
using Obligatorio.Entities;
using Obligatorio.Logica.Interfaces;

namespace Obligatorio.Logica
{
    public class DepositoLOGICA : IDepositoLOGICA
    {
        private IDepositoDAL _depositoDAL = new DepositoDAL();

        public void Guardar(Deposito deposito)
        {
            if (string.IsNullOrWhiteSpace(deposito.Nombre))
            {
                throw new Exception("El nombre del deposito es obligatorio.");
            }
            _depositoDAL.Insertar(deposito);
        }

        public List<Deposito> ObtenerTodos()
        {
            return _depositoDAL.ListarTodos();
        }
    }
}
