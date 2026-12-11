using System;
using System.Collections.Generic;
using System.Text;
using Obligatorio.Entities;

namespace Obligatorio.Logica.Interfaces
{
    public interface IPagoLOGICA
    {
        void RegistrarPago(Pago pago);
        decimal CalcularSaldoPendiente(int idContratacion);
        List<Pago> ObtenerPagosPorContratacion(int idContratacion);
    }
}
