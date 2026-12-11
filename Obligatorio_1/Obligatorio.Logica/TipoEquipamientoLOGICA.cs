using System;
using System.Collections.Generic;
using Obligatorio.DAL;
using Obligatorio.DAL.Interfaces;
using Obligatorio.Entities;
using Obligatorio.Logica.Interfaces;

namespace Obligatorio.Logica
{
    public class TipoEquipamientoLOGICA : ITipoEquipamientoLOGICA
    {
        private ITipoEquipamientoDAL _tipoDAL;

        public TipoEquipamientoLOGICA()
        {
            _tipoDAL = new TipoEquipamientoDAL();
        }

        public void Guardar(TipoEquipamiento tipoEquipamiento)
        {
            if (string.IsNullOrWhiteSpace(tipoEquipamiento.Nombre))
            {
                throw new Exception("El nombre del tipo de equipamiento es obligatorio.");
            }
            _tipoDAL.Insertar(tipoEquipamiento);
        }

        public List<TipoEquipamiento> ObtenerTodos()
        {
            return _tipoDAL.ListarTodos();
        }
    }
}