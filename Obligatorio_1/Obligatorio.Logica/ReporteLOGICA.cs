using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Obligatorio.DAL;

namespace Obligatorio.Logica
{
    public class ReporteLOGICA
    {
        private ReporteDAL _reporteDAL = new ReporteDAL();

        public DataTable ObtenerEquiposMasAlquilados() 
        { 
            return _reporteDAL.ObtenerEquiposMasAlquilados(); 
        }

        public DataTable ObtenerContratacionesPorCliente() 
        { 
            return _reporteDAL.ObtenerContratacionesPorCliente(); 
        }

        public DataTable ObtenerEstadoCuentas() 
        { 
            return _reporteDAL.ObtenerEstadoCuentas(); 
        }

        public DataTable ObtenerIncidenciasDevoluciones() 
        { 
            return _reporteDAL.ObtenerIncidenciasDevoluciones(); 
        }

        public DataTable ObtenerDisponibilidadEquipos(DateTime fechaInicio, DateTime fechaFin)
        {
            return _reporteDAL.ObtenerDisponibilidadEquipos(fechaInicio, fechaFin);
        }
    }
}
