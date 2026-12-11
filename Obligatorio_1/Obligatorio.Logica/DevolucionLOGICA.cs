using System;
using System.Collections.Generic;
using System.Text;
using Obligatorio.DAL;
using Obligatorio.DAL.Interfaces;
using Obligatorio.Entities;
using Obligatorio.Logica.Interfaces;

namespace Obligatorio.Logica
{
    public class DevolucionLOGICA : IDevolucionLOGICA
    {
        private IDevolucionDAL _devolucionDAL;
        private IContratacionDAL _contratacionDAL;

        public DevolucionLOGICA()
        {
            _devolucionDAL = new DevolucionDAL();
            _contratacionDAL = new ContratacionDAL();
        }

        public void RegistrarDevolucion(Devolucion devolucion)
        {
            Contratacion contrato = _contratacionDAL.ObtenerPorId(devolucion.IdContratacion);
            if (contrato == null)
                throw new Exception("La contratacion asociada no existe.");

            Devolucion devolucionExistente = _devolucionDAL.ObtenerPorContratacion(devolucion.IdContratacion);
            if (devolucionExistente != null)
                throw new Exception("Esta contratacion ya tiene una devolucion registrada.");

            if (string.IsNullOrWhiteSpace(devolucion.Estado))
                throw new Exception("Debe indicar el estado en que se recibe el equipo.");

            if (devolucion.CargosAdicionales > 0 && string.IsNullOrWhiteSpace(devolucion.Danios))
                throw new Exception("Si hay cargos adicionales, debe detallar los daños ocasionados.");

            _devolucionDAL.Insertar(devolucion);
        }

        public List<Devolucion> ObtenerTodos()
        {
            return _devolucionDAL.ListarTodos();
        }

        public Devolucion ObtenerPorContratacion(int idContratacion)
        {
            return _devolucionDAL.ObtenerPorContratacion(idContratacion);
        }
    }
}
