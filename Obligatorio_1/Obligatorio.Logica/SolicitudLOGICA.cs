using System;
using System.Collections.Generic;
using System.Text;
using Obligatorio.DAL;
using Obligatorio.DAL.Interfaces;
using Obligatorio.Entities;
using Obligatorio.Entities.Enumerados;
using Obligatorio.Logica.Interfaces;

namespace Obligatorio.Logica
{
    public class SolicitudLOGICA : ISolicitudLOGICA
    {
        private ISolicitudDAL _solicitudDAL;
        private IEquipoDAL _equipoDAL;
        private IEventoDAL _eventoDAL;

        public SolicitudLOGICA()
        {
            _solicitudDAL = new SolicitudDAL();
            _equipoDAL = new EquipoDAL();
            _eventoDAL = new EventoDAL();
        }

        public void RegistrarSolicitud(Solicitud solicitud)
        {
            if (solicitud.IdCliente <= 0 || solicitud.IdEvento <= 0)
                throw new Exception("Debe asociar un cliente y un evento a la solicitud.");

            if (solicitud.Detalles == null || solicitud.Detalles.Count == 0)
                throw new Exception("Debe agregar al menos un equipo a la solicitud.");

            solicitud.EstadoSolicitud = EstadoSolicitud.Pendiente;
            _solicitudDAL.Insertar(solicitud);
        }

        public bool VerificarDisponibilidad(Solicitud solicitud)
        {
            Evento eventoAsociado = _eventoDAL.ObtenerPorId(solicitud.IdEvento);
            if (eventoAsociado == null)
                throw new Exception("El evento asociado no existe.");

            foreach (var detalle in solicitud.Detalles)
            {
                int disponibles = _equipoDAL.ObtenerCantidadDisponible(detalle.IdTipoEquipamiento, eventoAsociado.Fecha, eventoAsociado.Fecha);

                if (detalle.Cantidad > disponibles)
                {
                    return false;
                }
            }
            return true;
        }

        public void AceptarSolicitud(int idSolicitud)
        {
            Solicitud solicitud = _solicitudDAL.ObtenerPorId(idSolicitud);
            if (solicitud == null)
                throw new Exception("La solicitud no existe.");

            if (!VerificarDisponibilidad(solicitud))
            {
                throw new Exception("No se puede aceptar la solicitud porque no hay equipos disponibles en las fechas del evento.");
            }

            _solicitudDAL.ActualizarEstado(idSolicitud, EstadoSolicitud.Aceptada.ToString());
        }

        public void RechazarSolicitud(int idSolicitud, string motivo)
        {
            _solicitudDAL.ActualizarEstado(idSolicitud, EstadoSolicitud.Rechazada.ToString(), motivo);
        }

        public List<Solicitud> ObtenerTodos()
        {
            return _solicitudDAL.ListarTodos();
        }
    }
}

