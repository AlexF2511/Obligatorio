using System;
using System.Collections.Generic;
using System.Text;
using Obligatorio.DAL;
using Obligatorio.DAL.Interfaces;
using Obligatorio.Entities;
using Obligatorio.Logica.Interfaces;

namespace Obligatorio.Logica
{
    public class PagoLOGICA : IPagoLOGICA
    {
        private IPagoDAL _pagoDAL;
        private IContratacionDAL _contratacionDAL;

        public PagoLOGICA()
        {
            _pagoDAL = new PagoDAL();
            _contratacionDAL = new ContratacionDAL();
        }

        public decimal CalcularSaldoPendiente(int idContratacion)
        {
            Contratacion contrato = _contratacionDAL.ObtenerPorId(idContratacion);
            if (contrato == null) throw new Exception("La contratacion no existe.");

            decimal totalContrato = contrato.Importe;
            decimal totalPagado = 0;
            decimal cargosPorDanios = 0;

            List<Pago> pagosRealizados = _pagoDAL.ListarPorContratacion(idContratacion);
            foreach (var p in pagosRealizados) totalPagado += p.Importe;

            IDevolucionDAL devDAL = new DevolucionDAL();
            Devolucion dev = devDAL.ObtenerPorContratacion(idContratacion);
            if (dev != null) cargosPorDanios = dev.CargosAdicionales;

            return (totalContrato + cargosPorDanios) - totalPagado;
        }

        public List<Pago> ObtenerPagosPorContratacion(int idContratacion)
        {
            return _pagoDAL.ListarPorContratacion(idContratacion);
        }

        public void RegistrarPago(Pago pago)
        {
            if (pago.Importe <= 0)
                throw new Exception("El importe del pago debe ser mayor a 0.");

            decimal saldoPendiente = CalcularSaldoPendiente(pago.IdContratacion);

            if (pago.Importe > saldoPendiente)
            {
                throw new Exception($"El importe a pagar (${pago.Importe}) supera el saldo pendiente (${saldoPendiente}).");
            }

            _pagoDAL.Insertar(pago);
        }
    }
}
