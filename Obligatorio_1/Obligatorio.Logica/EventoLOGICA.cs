using System;
using System.Collections.Generic;
using System.Text;
using Obligatorio.DAL;
using Obligatorio.DAL.Interfaces;
using Obligatorio.Entities;
using Obligatorio.Logica.Interfaces;

namespace Obligatorio.Logica
{
    public class EventoLOGICA : IEventoLOGICA
    {
        private IEventoDAL _eventoDAL = new EventoDAL();
        public void Guardar(Evento evento)
        {
            if (string.IsNullOrWhiteSpace(evento.Ubicacion))
                throw new Exception("La ubicacion es obligatoria.");

            if (evento.CantAsist <= 0)
                throw new Exception("La cantidad de asistentes debe ser mayor a 0.");

            if (evento.HoraInicio.TimeOfDay >= evento.HoraFin.TimeOfDay)
                throw new Exception("La hora de fin debe ser posterior a la hora de inicio.");

            if (evento.IdCliente <= 0 || evento.IdTipoEvento <= 0)
                throw new Exception("Debe seleccionar un cliente y un tipo de evento.");

            _eventoDAL.Insertar(evento);
        }

        public List<Evento> ObtenerTodos()
        {
            return _eventoDAL.ListarTodos();
        }
    }
}
