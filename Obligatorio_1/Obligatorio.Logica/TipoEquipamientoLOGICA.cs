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
            // Instanciamos la DAL
            _tipoDAL = new TipoEquipamientoDAL();
        }

        public void Guardar(TipoEquipamiento tipoEquipamiento)
        {
            // Regla de negocio: El nombre no puede estar vacío
            if (string.IsNullOrWhiteSpace(tipoEquipamiento.Nombre))
            {
                throw new Exception("El nombre del tipo de equipamiento es obligatorio.");
            }

            // Si pasa la validación, lo guardamos en la base de datos
            _tipoDAL.Insertar(tipoEquipamiento);
        }

        public List<TipoEquipamiento> ObtenerTodos()
        {
            return _tipoDAL.ListarTodos();
        }
    }
}