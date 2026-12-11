using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using Obligatorio.DAL.Interfaces;
using Obligatorio.Entities;
using Obligatorio.Entities.Enumerados;

namespace Obligatorio.DAL
{
    public class SolicitudDAL : ISolicitudDAL
    {
        public void Insertar(Solicitud solicitud)
        {
            SqlConnection connection = Conexion.ObtenerConexion();
            try
            {
                connection.Open();
                string sqlSolicitud = @"insert into Solicitud (Fecha, Estado, Observacion, IDCliente, IDEvento) 
                                        values (@Fecha, @Estado, @Observacion, @IDCliente, @IDEvento)";

                SqlCommand cmdSol = new SqlCommand(sqlSolicitud, connection);
                cmdSol.Parameters.AddWithValue("@Fecha", solicitud.Fecha);
                cmdSol.Parameters.AddWithValue("@Estado", solicitud.EstadoSolicitud.ToString());
                cmdSol.Parameters.AddWithValue("@Observacion", solicitud.Observacion);
                cmdSol.Parameters.AddWithValue("@IDCliente", solicitud.IdCliente);
                cmdSol.Parameters.AddWithValue("@IDEvento", solicitud.IdEvento);

                cmdSol.ExecuteNonQuery();

                //obtener el ID de la solicitud que se acaba de crear
                string sqlUltimoId = "SELECT MAX(IDSolicitud) FROM Solicitud";
                SqlCommand cmdMax = new SqlCommand(sqlUltimoId, connection);
                int idSolicitudGenerado = Convert.ToInt32(cmdMax.ExecuteScalar());

                foreach (DetalleSolicitud detalle in solicitud.Detalles)
                {
                    string sqlDetalle = @"insert into DetalleSolicitud (IDSolicitud, IDTipoEquipamiento, Cantidad) 
                                          values (@IDSolicitud, @IDTipoEquipamiento, @Cantidad)";
                    SqlCommand cmdDet = new SqlCommand(sqlDetalle, connection);
                    cmdDet.Parameters.AddWithValue("@IDSolicitud", idSolicitudGenerado);
                    cmdDet.Parameters.AddWithValue("@IDTipoEquipamiento", detalle.IdTipoEquipamiento);
                    cmdDet.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);

                    cmdDet.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar la solicitud: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public List<Solicitud> ListarTodos()
        {
            List<Solicitud> lista = new List<Solicitud>();
            SqlConnection connection = Conexion.ObtenerConexion();
            SqlDataReader lector = null;

            try
            {
                connection.Open();
                string sql = "select IDSolicitud, Fecha, Estado, Observacion, IDCliente, IDEvento " +
                    "         from Solicitud";
                SqlCommand comando = new SqlCommand(sql, connection);

                lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    Solicitud s = new Solicitud();
                    s.IdSolicitud = Convert.ToInt32(lector["IDSolicitud"]);
                    s.Fecha = Convert.ToDateTime(lector["Fecha"]);
                    s.EstadoSolicitud = (EstadoSolicitud)Enum.Parse(typeof(EstadoSolicitud), lector["Estado"].ToString());
                    s.Observacion = lector["Observacion"].ToString();
                    s.IdCliente = Convert.ToInt32(lector["IDCliente"]);
                    s.IdEvento = Convert.ToInt32(lector["IDEvento"]);

                    lista.Add(s);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar solicitudes: " + ex.Message);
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

        public void ActualizarEstado(int idSolicitud, string nuevoEstado, string observacion = null)
        {
            SqlConnection connection = Conexion.ObtenerConexion();
            try
            {
                connection.Open();
                string sql = "update Solicitud " +
                    "         set Estado = @Estado " +
                    "         where IDSolicitud = @IDSolicitud";

                if (observacion != null) sql = "update Solicitud " +
                        "                       set Estado = @Estado, Observacion = @Observacion " +
                        "                       where IDSolicitud = @IDSolicitud";

                SqlCommand comando = new SqlCommand(sql, connection);
                comando.Parameters.AddWithValue("@Estado", nuevoEstado);
                comando.Parameters.AddWithValue("@IDSolicitud", idSolicitud);
                if (observacion != null) comando.Parameters.AddWithValue("@Observacion", observacion);

                comando.ExecuteNonQuery();
            }
            catch (Exception ex) 
            { 
                throw new Exception("Error al actualizar el estado: " + ex.Message); 
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public Solicitud ObtenerPorId(int idSolicitud)
        {
            Solicitud solicitud = null;
            SqlConnection connection = Conexion.ObtenerConexion();
            SqlDataReader lector = null;

            try
            {
                connection.Open();
                string sql = "select IDSolicitud, Fecha, Estado, Observacion, IDCliente, IDEvento" +
                    "         from Solicitud " +
                    "         where IDSolicitud = @IDSolicitud";
                SqlCommand comando = new SqlCommand(sql, connection);
                comando.Parameters.AddWithValue("@IDSolicitud", idSolicitud);
                lector = comando.ExecuteReader();

                if (lector.Read())
                {
                    solicitud = new Solicitud();
                    solicitud.IdSolicitud = Convert.ToInt32(lector["IDSolicitud"]);
                    solicitud.Fecha = Convert.ToDateTime(lector["Fecha"]);
                    solicitud.EstadoSolicitud = (EstadoSolicitud)Enum.Parse(typeof(EstadoSolicitud), lector["Estado"].ToString());
                    solicitud.Observacion = lector["Observacion"].ToString();
                    solicitud.IdCliente = Convert.ToInt32(lector["IDCliente"]);
                    solicitud.IdEvento = Convert.ToInt32(lector["IDEvento"]);
                    solicitud.Detalles = new List<DetalleSolicitud>();
                }
                lector.Close();

                if (solicitud != null)
                {
                    string sqlDetalles = "select IDDetalleSolicitud, IDTipoEquipamiento, Cantidad " +
                        "                 from DetalleSolicitud " +
                        "                 where IDSolicitud = @IDSolicitud";
                    SqlCommand cmdDet = new SqlCommand(sqlDetalles, connection);
                    cmdDet.Parameters.AddWithValue("@IDSolicitud", idSolicitud);
                    SqlDataReader lectorDet = cmdDet.ExecuteReader();

                    while (lectorDet.Read())
                    {
                        DetalleSolicitud d = new DetalleSolicitud();
                        d.IdDetalleSolicitud = Convert.ToInt32(lectorDet["IDDetalleSolicitud"]);
                        d.IdSolicitud = idSolicitud;
                        d.IdTipoEquipamiento = Convert.ToInt32(lectorDet["IDTipoEquipamiento"]);
                        d.Cantidad = Convert.ToInt32(lectorDet["Cantidad"]);
                        solicitud.Detalles.Add(d);
                    }
                    lectorDet.Close();
                }
            }
            catch (Exception ex) { throw new Exception("Error al obtener solicitud: " + ex.Message); }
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
            return solicitud;
        }
    }
}
