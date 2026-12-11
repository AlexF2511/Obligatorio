using System;
using System.Collections.Generic;
using System.Text;
using Obligatorio.Entities;

namespace Obligatorio.DAL.Interfaces
{
    public interface IDevolucionDAL
    {
        void Insertar(Devolucion devolucion);
        List<Devolucion> ListarTodos();
        Devolucion ObtenerPorContratacion(int idContratacion);
    }
}
