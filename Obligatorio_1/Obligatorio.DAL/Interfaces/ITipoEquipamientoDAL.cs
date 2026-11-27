using Obligatorio.Entities;

namespace Obligatorio.DAL.Interfaces
{
    public interface ITipoEquipamientoDAL
    {
        void Insertar(TipoEquipamiento tipoEquipamiento);
        List<TipoEquipamiento> ListarTodos();
    }
}
