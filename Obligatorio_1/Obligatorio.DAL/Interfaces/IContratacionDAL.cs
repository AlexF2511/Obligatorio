using System;
using System.Collections.Generic;
using System.Text;
using Obligatorio.Entities;

namespace Obligatorio.DAL.Interfaces
{
    public interface IContratacionDAL
    {
        void Insertar(Contratacion contratacion);
        List<Contratacion> ListarTodos();
        Contratacion ObtenerPorId(int idContratacion);
        void AsignarEquipo(int idContratacion, int idDetalleContratacion, int idEquipo);
    }
}
