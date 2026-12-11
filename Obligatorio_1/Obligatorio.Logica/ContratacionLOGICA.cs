using System;
using System.Collections.Generic;
using Obligatorio.DAL;
using Obligatorio.DAL.Interfaces;
using Obligatorio.Entities;
using Obligatorio.Entities.Enumerados;
using Obligatorio.Logica.Interfaces;

namespace Obligatorio.Logica
{
    public class ContratacionLOGICA : IContratacionLOGICA
    {
        private IContratacionDAL _contratacionDAL;
        private ISolicitudDAL _solicitudDAL;
        public ContratacionLOGICA()
        {
            _contratacionDAL = new ContratacionDAL();
            _solicitudDAL = new SolicitudDAL();
        }
        public void AsignarEquipo(int idContratacion, int idDetalleContratacion, int idEquipo)
        {
            _contratacionDAL.AsignarEquipo(idContratacion, idDetalleContratacion, idEquipo);
        }

        public void GenerarContratacion(int idSolicitud, DateTime fechaInicio, DateTime fechaFin)
        {
            Solicitud solicitud = _solicitudDAL.ObtenerPorId(idSolicitud);
            if (solicitud == null)
            {
                throw new Exception("La solicitud no existe.");
            }

            if (solicitud.EstadoSolicitud != EstadoSolicitud.Aceptada)
            {
                throw new Exception("Solo se pueden generar contrataciones de solicitudes aceptadas.");
            }

            int dias = (fechaFin - fechaInicio).Days;
            if (dias <= 0) dias = 1;

            Contratacion nueva = new Contratacion();
            nueva.IdSolicitud = idSolicitud;
            nueva.FechaContratacion = DateTime.Now;
            nueva.FechaInicio = fechaInicio;
            nueva.FechaFin = fechaFin;
            nueva.Detalles = new List<DetalleContratacion>();

            decimal importeTotal = 0;
            decimal precioBaseDia = 100.00m;

            foreach (var detSol in solicitud.Detalles)
            {
                DetalleContratacion detCont = new DetalleContratacion();
                detCont.Cantidad = detSol.Cantidad;
                detCont.PrecioUnitario = precioBaseDia * dias;

                decimal subtotal = detCont.Cantidad * detCont.PrecioUnitario;
                importeTotal += subtotal;

                nueva.Detalles.Add(detCont);
            }

            nueva.Importe = importeTotal;

            _contratacionDAL.Insertar(nueva);
        }

        public List<Contratacion> ObtenerTodos()
        {
            return _contratacionDAL.ListarTodos();
        }
    }
}
