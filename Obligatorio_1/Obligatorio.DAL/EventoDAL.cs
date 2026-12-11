using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using Obligatorio.DAL.Interfaces;
using Obligatorio.Entities;

namespace Obligatorio.DAL
{
    public class EventoDAL : IEventoDAL
    {
        public void Insertar(Evento evento)
        {
            SqlConnection connection = Conexion.ObtenerConexion();
            try
            {
                connection.Open();
                string sql = @"insert into Eventos (Fecha, Ubicacion, HoraInicio, HoraFin, CantAsist, IDCliente, IDTipoEvento) 
                               values (@Fecha, @Ubicacion, @HoraInicio, @HoraFin, @CantAsist, @IDCliente, @IDTipoEvento)";

                SqlCommand comando = new SqlCommand(sql, connection);
                comando.Parameters.AddWithValue("@Fecha", evento.Fecha);
                comando.Parameters.AddWithValue("@Ubicacion", evento.Ubicacion);
                comando.Parameters.AddWithValue("@HoraInicio", evento.HoraInicio);
                comando.Parameters.AddWithValue("@HoraFin", evento.HoraFin);
                comando.Parameters.AddWithValue("@CantAsist", evento.CantAsist);
                comando.Parameters.AddWithValue("@IDCliente", evento.IdCliente);
                comando.Parameters.AddWithValue("@IDTipoEvento", evento.IdTipoEvento);

                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar evento: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public Evento ObtenerPorId(int idEvento)
        {
            Evento evento = null;
            SqlConnection connection = Conexion.ObtenerConexion();
            SqlDataReader lector = null;
            try
            {
                connection.Open();
                string sql = "select IDEvento, Fecha, Ubicacion, HoraInicio, HoraFin, CantAsist, IDCliente, IDTipoEvento" +
                    "         from Eventos " +
                    "         where IDEvento = @IDEvento";
                SqlCommand comando = new SqlCommand(sql, connection);
                comando.Parameters.AddWithValue("@IDEvento", idEvento);
                lector = comando.ExecuteReader();

                if (lector.Read())
                {
                    evento = new Evento();
                    evento.IdEvento = Convert.ToInt32(lector["IDEvento"]);
                    evento.Fecha = Convert.ToDateTime(lector["Fecha"]);
                    evento.Ubicacion = lector["Ubicacion"].ToString();
                    evento.HoraInicio = Convert.ToDateTime(lector["HoraInicio"]);
                    evento.HoraFin = Convert.ToDateTime(lector["HoraFin"]);
                    evento.CantAsist = Convert.ToInt32(lector["CantAsist"]);
                    evento.IdCliente = Convert.ToInt32(lector["IDCliente"]);
                    evento.IdTipoEvento = Convert.ToInt32(lector["IDTipoEvento"]);
                }
            }
            catch (Exception ex) 
            { 
                throw new Exception("Error al obtener evento: " + ex.Message); 
            }
            finally
            {
                if (lector != null && !lector.IsClosed) lector.Close();
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return evento;
        }

        public List<Evento> ListarTodos()
        {
            List<Evento> lista = new List<Evento>();
            SqlConnection connection = Conexion.ObtenerConexion();
            SqlDataReader lector = null;

            try
            {
                connection.Open();
                string sql = "select IDEvento, Fecha, Ubicacion, HoraInicio, HoraFin, CantAsist, IDCliente, IDTipoEvento " +
                             "from Eventos";
                SqlCommand comando = new SqlCommand(sql, connection);
                lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    Evento e = new Evento();
                    e.IdEvento = Convert.ToInt32(lector["IDEvento"]);
                    e.Fecha = Convert.ToDateTime(lector["Fecha"]);
                    e.Ubicacion = lector["Ubicacion"].ToString();
                    e.HoraInicio = Convert.ToDateTime(lector["HoraInicio"]);
                    e.HoraFin = Convert.ToDateTime(lector["HoraFin"]);
                    e.CantAsist = Convert.ToInt32(lector["CantAsist"]);
                    e.IdCliente = Convert.ToInt32(lector["IDCliente"]);
                    e.IdTipoEvento = Convert.ToInt32(lector["IDTipoEvento"]);
                    lista.Add(e);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar eventos: " + ex.Message);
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
