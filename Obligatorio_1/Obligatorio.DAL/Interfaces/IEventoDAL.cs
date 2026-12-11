using System;
using System.Collections.Generic;
using System.Text;
using Obligatorio.Entities;

namespace Obligatorio.DAL.Interfaces
{
    public interface IEventoDAL
    {
        void Insertar(Evento evento);
        Evento ObtenerPorId(int idEvento);
        List<Evento> ListarTodos();
    }
}
