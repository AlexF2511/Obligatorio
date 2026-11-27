using System;
using System.Collections.Generic;
using System.Text;
using Obligatorio.Entities;

namespace Obligatorio.Logica.Interfaces
{
    public interface ITipoEquipamientoLOGICA
    {
        void Guardar(TipoEquipamiento tipoEquipamiento);
        List<TipoEquipamiento> ObtenerTodos();
    }
}
