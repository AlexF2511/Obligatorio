using Obligatorio.Entities;

namespace Obligatorio.Logica.Interfaces
{
    public interface IContratacionLOGICA
    {
        void GenerarContratacion(int idSolicitud, DateTime fechaInicio, DateTime fechaFin);
        List<Contratacion> ObtenerTodos();
        void AsignarEquipo(int idContratacion, int idDetalleContratacion, int idEquipo);
    }
}
