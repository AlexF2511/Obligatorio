using System;
using System.Collections.Generic;
using System.Text;
using Obligatorio.Entities;

namespace Obligatorio.Logica.Interfaces
{
    public interface IEventoLOGICA
    {
        void Guardar(Evento evento);
        List<Evento> ObtenerTodos();
    }
}
