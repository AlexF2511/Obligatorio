using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using Obligatorio.DAL.Interfaces;
using Obligatorio.Entities;

namespace Obligatorio.DAL
{
    public class DevolucionDAL : IDevolucionDAL
    {
        public void Insertar(Devolucion devolucion)
        {
            SqlConnection connection = Conexion.ObtenerConexion();
            try
            {
                connection.Open();
                string sql = @"insert into Devolucion (IDContratacion, Fecha, Estado, Observacion, Danios, Faltantes, RequiereMantenimiento, CargosAdicionales, Ubicacion) 
                               values (@IDContratacion, @Fecha, @Estado, @Observacion, @Danios, @Faltantes, @RequiereMantenimiento, @CargosAdicionales, @Ubicacion)";

                SqlCommand comando = new SqlCommand(sql, connection);
                comando.Parameters.AddWithValue("@IDContratacion", devolucion.IdContratacion);
                comando.Parameters.AddWithValue("@Fecha", devolucion.Fecha);
                comando.Parameters.AddWithValue("@Estado", devolucion.Estado);
                comando.Parameters.AddWithValue("@Observacion", devolucion.Observacion);
                comando.Parameters.AddWithValue("@Danios", devolucion.Danios ?? (object)DBNull.Value);
                comando.Parameters.AddWithValue("@Faltantes", devolucion.Faltantes ?? (object)DBNull.Value);
                comando.Parameters.AddWithValue("@RequiereMantenimiento", devolucion.RequiereMantenimiento);
                comando.Parameters.AddWithValue("@CargosAdicionales", devolucion.CargosAdicionales);
                comando.Parameters.AddWithValue("@Ubicacion", devolucion.Ubicacion);

                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al registrar la devolucion: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public List<Devolucion> ListarTodos()
        {
            List<Devolucion> lista = new List<Devolucion>();
            SqlConnection connection = Conexion.ObtenerConexion();
            SqlDataReader lector = null;

            try
            {
                connection.Open();
                string sql = "select IDDevolucion, IDContratacion, Fecha, Estado, Observacion, Danios, Faltantes, RequiereMantenimiento, CargosAdicionales, Ubicacion " +
                    "         from Devolucion";
                SqlCommand comando = new SqlCommand(sql, connection);
                lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    Devolucion d = new Devolucion();
                    d.IdDevolucion = Convert.ToInt32(lector["IDDevolucion"]);
                    d.IdContratacion = Convert.ToInt32(lector["IDContratacion"]);
                    d.Fecha = Convert.ToDateTime(lector["Fecha"]);
                    d.Estado = lector["Estado"].ToString();
                    d.Observacion = lector["Observacion"].ToString();
                    d.Danios = lector["Danios"].ToString();
                    d.Faltantes = lector["Faltantes"].ToString();
                    d.RequiereMantenimiento = Convert.ToBoolean(lector["RequiereMantenimiento"]);
                    d.CargosAdicionales = Convert.ToDecimal(lector["CargosAdicionales"]);
                    d.Ubicacion = lector["Ubicacion"].ToString();
                    lista.Add(d);
                }
            }
            catch (Exception ex) 
            { 
                throw new Exception("Error al listar devoluciones: " + ex.Message); 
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

        public Devolucion ObtenerPorContratacion(int idContratacion)
        {
            Devolucion devolucion = null;
            SqlConnection connection = Conexion.ObtenerConexion();
            SqlDataReader lector = null;

            try
            {
                connection.Open();
                string sql = "select IDDevolucion, IDContratacion, Fecha, Estado, Observacion, Danios, Faltantes, RequiereMantenimiento, CargosAdicionales, Ubicacion " +
                    "         from Devolucion " +
                    "         where IDContratacion = @IDContratacion";
                SqlCommand comando = new SqlCommand(sql, connection);
                comando.Parameters.AddWithValue("@IDContratacion", idContratacion);
                lector = comando.ExecuteReader();

                if (lector.Read())
                {
                    devolucion = new Devolucion();
                    devolucion.IdDevolucion = Convert.ToInt32(lector["IDDevolucion"]);
                    devolucion.IdContratacion = Convert.ToInt32(lector["IDContratacion"]);
                    devolucion.Fecha = Convert.ToDateTime(lector["Fecha"]);
                    devolucion.Estado = lector["Estado"].ToString();
                    devolucion.Observacion = lector["Observacion"].ToString();
                    devolucion.Danios = lector["Danios"].ToString();
                    devolucion.Faltantes = lector["Faltantes"].ToString();
                    devolucion.RequiereMantenimiento = Convert.ToBoolean(lector["RequiereMantenimiento"]);
                    devolucion.CargosAdicionales = Convert.ToDecimal(lector["CargosAdicionales"]);
                    devolucion.Ubicacion = lector["Ubicacion"].ToString();
                }
            }
            catch (Exception ex) 
            { 
                throw new Exception("Error al buscar devolucion: " + ex.Message); 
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
            return devolucion;
        }
    }
}
