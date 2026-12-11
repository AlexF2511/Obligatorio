using System;
using System.Collections.Generic;
using System.Text;
using Obligatorio.Entities;

namespace Obligatorio.Logica.Interfaces
{
    public interface IDevolucionLOGICA
    {
        void RegistrarDevolucion(Devolucion devolucion);
        List<Devolucion> ObtenerTodos();
        Devolucion ObtenerPorContratacion(int idContratacion);
    }
}
