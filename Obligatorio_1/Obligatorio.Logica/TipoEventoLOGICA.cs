using System;
using System.Collections.Generic;
using System.Text;
using Obligatorio.DAL;
using Obligatorio.DAL.Interfaces;
using Obligatorio.Entities;
using Obligatorio.Logica.Interfaces;

namespace Obligatorio.Logica
{
    public class TipoEventoLOGICA : ITipoEventoLOGICA
    {
        private ITipoEventoDAL _tipoDAL = new TipoEventoDAL();
        public List<TipoEvento> ObtenerTodos()
        {
            return _tipoDAL.ListarTodos();
        }
    }
}
