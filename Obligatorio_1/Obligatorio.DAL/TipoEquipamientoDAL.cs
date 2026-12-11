using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using Obligatorio.DAL.Interfaces;
using Obligatorio.Entities;

namespace Obligatorio.DAL
{
    public class TipoEquipamientoDAL : ITipoEquipamientoDAL
    {
        public void Insertar(TipoEquipamiento tipoEquipamiento)
        {
            SqlConnection connection = Conexion.ObtenerConexion();
            try
            {
                connection.Open();
                string sql = @"insert into TipoEquipamiento (Nombre, Descripcion, EsIndividual) 
                               values (@Nombre, @Descripcion, @EsIndividual)";

                SqlCommand comando = new SqlCommand(sql, connection);
                comando.Parameters.AddWithValue("@Nombre", tipoEquipamiento.Nombre);
                comando.Parameters.AddWithValue("@Descripcion", tipoEquipamiento.Descripcion);
                comando.Parameters.AddWithValue("@EsIndividual", tipoEquipamiento.EsIndividual);
                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar tipo de equipamiento: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public List<TipoEquipamiento> ListarTodos()
        {
            List<TipoEquipamiento> lista = new List<TipoEquipamiento>();
            SqlConnection connection = Conexion.ObtenerConexion();
            SqlDataReader lector = null;

            try
            {
                connection.Open();
                string sql = "select IDTipoEquipamiento, Nombre, Descripcion, EsIndividual " +
                    "         from TipoEquipamiento";
                SqlCommand comando = new SqlCommand(sql, connection);

                lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    TipoEquipamiento t = new TipoEquipamiento();
                    t.IdTipoEquipamiento = Convert.ToInt32(lector["IDTipoEquipamiento"]);
                    t.Nombre = lector["Nombre"].ToString();
                    t.Descripcion = lector["Descripcion"].ToString();
                    t.EsIndividual = Convert.ToBoolean(lector["EsIndividual"]);

                    lista.Add(t);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar tipos de equipamiento: " + ex.Message);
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
