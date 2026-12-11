using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using Obligatorio.DAL.Interfaces;
using Obligatorio.Entities;

namespace Obligatorio.DAL
{
    public class TipoEventoDAL : ITipoEventoDAL
    {
        public List<TipoEvento> ListarTodos()
        {
            List<TipoEvento> lista = new List<TipoEvento>();
            SqlConnection connection = Conexion.ObtenerConexion();
            SqlDataReader lector = null;

            try
            {
                connection.Open();
                string sql = "select IDTipoEvento, Nombre, Descripcion " +
                    "         from TipoEvento";
                SqlCommand comando = new SqlCommand(sql, connection);
                lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    TipoEvento t = new TipoEvento();
                    t.IdTipoEvento = Convert.ToInt32(lector["IDTipoEvento"]);
                    t.Nombre = lector["Nombre"].ToString();
                    t.Descripcion = lector["Descripcion"].ToString();
                    lista.Add(t);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar tipos de evento: " + ex.Message);
            }
            finally
            {
                if (lector != null && !lector.IsClosed)
                {
                    lector.Close();
                }
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
            return lista;
        }
    }
}
