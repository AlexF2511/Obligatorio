using System;
using System.Collections.Generic;
using System.Text;
using Obligatorio.Entities;

namespace Obligatorio.DAL.Interfaces
{
    public interface IDepositoDAL
    {
        void Insertar(Deposito deposito);
        List<Deposito> ListarTodos();
    }
}
