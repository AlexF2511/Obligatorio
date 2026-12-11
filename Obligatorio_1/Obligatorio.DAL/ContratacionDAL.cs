using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using Obligatorio.DAL.Interfaces;
using Obligatorio.Entities;

namespace Obligatorio.DAL
{
    public class ContratacionDAL : IContratacionDAL
    {
        public void AsignarEquipo(int idContratacion, int idDetalleContratacion, int idEquipo)
        {
            SqlConnection connection = Conexion.ObtenerConexion();
            try
            {
                connection.Open();
                string sqlInsert = "insert into Equi_DetCont (IDEquipo, IDDetalleContratacion, IDContratacion) " +
                    "               values (@IDEquipo, @IDDetalle, @IDContratacion)";
                SqlCommand cmdInsert = new SqlCommand(sqlInsert, connection);
                cmdInsert.Parameters.AddWithValue("@IDEquipo", idEquipo);
                cmdInsert.Parameters.AddWithValue("@IDDetalle", idDetalleContratacion);
                cmdInsert.Parameters.AddWithValue("@IDContratacion", idContratacion);
                cmdInsert.ExecuteNonQuery();

                string sqlUpdate = "update Equipo " +
                    "               set Estado = 'Reservado' " +
                    "               where IDEquipo = @IDEquipo";
                SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, connection);
                cmdUpdate.Parameters.AddWithValue("@IDEquipo", idEquipo);
                cmdUpdate.ExecuteNonQuery();
            }
            catch (Exception ex) 
            { 
                throw new Exception("Error al asignar equipo: " + ex.Message); 
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public void Insertar(Contratacion contratacion)
        {
            SqlConnection connection = Conexion.ObtenerConexion();
            try
            {
                connection.Open();
                string sqlContratacion = @"insert into Contratacion (IDSolicitud, FechaContratacion, FechaInicio, FechaFin, Importe, Observacion) 
                                           values (@IDSolicitud, @FechaContratacion, @FechaInicio, @FechaFin, @Importe, @Observacion)";

                SqlCommand cmdCont = new SqlCommand(sqlContratacion, connection);
                cmdCont.Parameters.AddWithValue("@IDSolicitud", contratacion.IdSolicitud);
                cmdCont.Parameters.AddWithValue("@FechaContratacion", contratacion.FechaContratacion);
                cmdCont.Parameters.AddWithValue("@FechaInicio", contratacion.FechaInicio);
                cmdCont.Parameters.AddWithValue("@FechaFin", contratacion.FechaFin);
                cmdCont.Parameters.AddWithValue("@Importe", contratacion.Importe);
                cmdCont.Parameters.AddWithValue("@Observacion", contratacion.Observacion ?? (object)DBNull.Value);

                cmdCont.ExecuteNonQuery();

                string sqlMax = "select max(IDContratacion) " +
                    "            from Contratacion";
                SqlCommand cmdMax = new SqlCommand(sqlMax, connection);
                int idContratacionGenerado = Convert.ToInt32(cmdMax.ExecuteScalar());


                foreach (DetalleContratacion detalle in contratacion.Detalles)
                {
                    string sqlDetalle = @"insert into DetalleContratacion (IDContratacion, Cantidad, PrecioUnitario) 
                                          values (@IDContratacion, @Cantidad, @PrecioUnitario)";

                    SqlCommand cmdDet = new SqlCommand(sqlDetalle, connection);
                    cmdDet.Parameters.AddWithValue("@IDContratacion", idContratacionGenerado);
                    cmdDet.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                    cmdDet.Parameters.AddWithValue("@PrecioUnitario", detalle.PrecioUnitario);

                    cmdDet.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar la contratacion: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public List<Contratacion> ListarTodos()
        {
            List<Contratacion> lista = new List<Contratacion>();
            SqlConnection connection = Conexion.ObtenerConexion();
            SqlDataReader lector = null;

            try
            {
                connection.Open();
                string sql = "select IDContratacion, IDSolicitud, FechaContratacion, FechaInicio, FechaFin, Importe, Observacion " +
                    "         from Contratacion";
                SqlCommand comando = new SqlCommand(sql, connection);
                lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    Contratacion c = new Contratacion();
                    c.IdContratacion = Convert.ToInt32(lector["IDContratacion"]);
                    c.IdSolicitud = Convert.ToInt32(lector["IDSolicitud"]);
                    c.FechaContratacion = Convert.ToDateTime(lector["FechaContratacion"]);
                    c.FechaInicio = Convert.ToDateTime(lector["FechaInicio"]);
                    c.FechaFin = Convert.ToDateTime(lector["FechaFin"]);
                    c.Importe = Convert.ToDecimal(lector["Importe"]);
                    c.Observacion = lector["Observacion"].ToString();
                    lista.Add(c);
                }
            }
            catch (Exception ex) 
            { 
                throw new Exception("Error al listar contrataciones: " + ex.Message); 
            }
            finally
            {
                if (lector != null && !lector.IsClosed) lector.Close();
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return lista;
        }

        public Contratacion ObtenerPorId(int idContratacion)
        {
            Contratacion contratacion = null;
            SqlConnection connection = Conexion.ObtenerConexion();
            SqlDataReader lector = null;

            try
            {
                connection.Open();
                string sql = "select IDContratacion, IDSolicitud, FechaContratacion, FechaInicio, FechaFin, Importe, Observacion " +
                    "         from Contratacion " +
                    "         where IDContratacion = @IDContratacion";
                SqlCommand comando = new SqlCommand(sql, connection);
                comando.Parameters.AddWithValue("@IDContratacion", idContratacion);
                lector = comando.ExecuteReader();

                if (lector.Read())
                {
                    contratacion = new Contratacion();
                    contratacion.IdContratacion = Convert.ToInt32(lector["IDContratacion"]);
                    contratacion.IdSolicitud = Convert.ToInt32(lector["IDSolicitud"]);
                    contratacion.FechaContratacion = Convert.ToDateTime(lector["FechaContratacion"]);
                    contratacion.FechaInicio = Convert.ToDateTime(lector["FechaInicio"]);
                    contratacion.FechaFin = Convert.ToDateTime(lector["FechaFin"]);
                    contratacion.Importe = Convert.ToDecimal(lector["Importe"]);
                    contratacion.Observacion = lector["Observacion"].ToString();
                }
            }
            catch (Exception ex) 
            { 
                throw new Exception("Error al obtener contratacion: " + ex.Message); 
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
            return contratacion;
        }
    }
}
