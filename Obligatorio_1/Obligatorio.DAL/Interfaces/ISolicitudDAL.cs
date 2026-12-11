using System;
using System.Collections.Generic;
using System.Text;
using Obligatorio.Entities;

namespace Obligatorio.DAL.Interfaces
{
    public interface ISolicitudDAL
    {
        void Insertar(Solicitud solicitud);
        List<Solicitud> ListarTodos();
        void ActualizarEstado(int idSolicitud, string nuevoEstado, string observacion = null);
        Solicitud ObtenerPorId(int idSolicitud);
    }
}
