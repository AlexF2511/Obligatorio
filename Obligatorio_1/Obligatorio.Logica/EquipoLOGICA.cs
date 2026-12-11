using System;
using System.Collections.Generic;
using System.Text;
using Obligatorio.DAL;
using Obligatorio.DAL.Interfaces;
using Obligatorio.Entities;
using Obligatorio.Logica.Interfaces;

namespace Obligatorio.Logica
{
    public class EquipoLOGICA : IEquipoLOGICA
    {
        private IEquipoDAL _equipoDAL;

        public EquipoLOGICA()
        {
            _equipoDAL = new EquipoDAL();
        }

        public void Guardar(Equipo equipo)
        {
            ValidarDatosEquipo(equipo);

            if (equipo.IdEquipo == 0)
            {
                _equipoDAL.Insertar(equipo);
            }
            else
            {
                _equipoDAL.Modificar(equipo);
            }
        }

        public void Modificar(Equipo equipo)
        {
            ValidarDatosEquipo(equipo);
            _equipoDAL.Modificar(equipo);
        }

        public List<Equipo> ObtenerTodos()
        {

            return _equipoDAL.ListarTodos();
        }

        public List<Equipo> ObtenerPorTipo(int idTipoEquipamiento)
        {
            return _equipoDAL.ListarPorTipo(idTipoEquipamiento);
        }

        public int ConsultarDisponibilidad(int idTipoEquipamiento, DateTime fechaInicio, DateTime fechaFin)
        {
            if (fechaInicio > fechaFin)
            {
                throw new Exception("La fecha de inicio no puede ser posterior a la fecha de fin.");
            }
            return _equipoDAL.ObtenerCantidadDisponible(idTipoEquipamiento, fechaInicio, fechaFin);
        }

        private void ValidarDatosEquipo(Equipo equipo)
        {
            if (string.IsNullOrWhiteSpace(equipo.Codigo))
            {
                throw new Exception("El codigo del equipo es obligatorio.");
            }
            if (equipo.IdDeposito <= 0 || equipo.IdTipoEquipamiento <= 0)
            {
                throw new Exception("Debe seleccionar un deposito y un tipo de equipamiento valido.");
            }
        }
    }
}