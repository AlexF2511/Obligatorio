using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Obligatorio.DAL
{
    public class Conexion
    {
        public static SqlConnection ObtenerConexion()
        {
            string cadenaConexion = File.ReadAllText("cadena.txt").Trim();
            return new SqlConnection(cadenaConexion);
        }
    }
}
