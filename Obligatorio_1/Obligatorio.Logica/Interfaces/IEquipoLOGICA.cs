using System;
using System.Collections.Generic;
using System.Text;
using Obligatorio.Entities;

namespace Obligatorio.Logica.Interfaces
{
    public interface IEquipoLOGICA
    {
        void Guardar(Equipo equipo);
        void Modificar(Equipo equipo);
        List<Equipo> ObtenerTodos();
        List<Equipo> ObtenerPorTipo(int idTipoEquipamiento);
        int ConsultarDisponibilidad(int idTipoEquipamiento, DateTime fechaInicio, DateTime fechaFin);
    }
}
