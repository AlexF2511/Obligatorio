using System.Collections.Generic;
using Obligatorio.Entities;

namespace Obligatorio.DAL.Interfaces
{
    public interface IPagoDAL
    {
        void Insertar(Pago pago);
        List<Pago> ListarPorContratacion(int idContratacion);
    }
}