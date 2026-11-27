using Obligatorio.Entities;

namespace Obligatorio.Logica.Interfaces
{
    public interface IDepositoLOGICA
    {
        void Guardar(Deposito deposito);
        List<Deposito> ObtenerTodos();
    }
}