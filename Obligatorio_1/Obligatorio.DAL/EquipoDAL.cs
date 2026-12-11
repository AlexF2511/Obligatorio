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
    public class EquipoDAL : IEquipoDAL
    {
        public void Insertar(Equipo equipo)
        {
            SqlConnection connection = Conexion.ObtenerConexion();
            try
            {
                connection.Open();
                string sql = @"insert into Equipo (Codigo, Estado, FechaAdquisicion, Observacion, IDTipoEquipamiento, IDDeposito)
                               values (@Codigo, @Estado, @FechaAdquisicion, @Observacion, @IDTipoEquipamiento, @IDDeposito)";
                SqlCommand comando = new SqlCommand(sql, connection);
                comando.Parameters.AddWithValue("@Codigo", equipo.Codigo);
                comando.Parameters.AddWithValue("@Estado", equipo.Estado.ToString());
                comando.Parameters.AddWithValue("@FechaAdquisicion", equipo.FechaAdquisicion);
                comando.Parameters.AddWithValue("@Observacion", equipo.Observacion);
                comando.Parameters.AddWithValue("@IDTipoEquipamiento", equipo.IdTipoEquipamiento);
                comando.Parameters.AddWithValue("@IDDeposito", equipo.IdDeposito);
                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar equipo: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public List<Equipo> ListarTodos()
        {
            List<Equipo> lista = new List<Equipo>();
            SqlConnection connection = Conexion.ObtenerConexion();
            SqlDataReader lector = null;

            try
            {
                connection.Open();
                string sql = "select IDEquipo, Codigo, Estado, FechaAdquisicion, Observacion, IDTipoEquipamiento, IDDeposito " +
                             "from Equipo";
                SqlCommand comando = new SqlCommand(sql, connection);
                lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    Equipo e = new Equipo();
                    e.IdEquipo = Convert.ToInt32(lector["IDEquipo"]);
                    e.Codigo = lector["Codigo"].ToString();

                    string estadoString = lector["Estado"].ToString();
                    e.Estado = (EstadoEquipo)Enum.Parse(typeof(EstadoEquipo), estadoString);
                    e.FechaAdquisicion = Convert.ToDateTime(lector["FechaAdquisicion"]);
                    if (lector["Observacion"] == DBNull.Value)
                        e.Observacion = null;
                    else
                        e.Observacion = lector["Observacion"].ToString();
                    e.IdTipoEquipamiento = Convert.ToInt32(lector["IDTipoEquipamiento"]);
                    e.IdDeposito = Convert.ToInt32(lector["IDDeposito"]);

                    lista.Add(e);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar todos los equipos: " + ex.Message);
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

        public List<Equipo> ListarPorTipo(int idTipoEquipamiento)
        {
            List<Equipo> lista = new List<Equipo>();
            SqlConnection connection = Conexion.ObtenerConexion();
            SqlDataReader lector = null;

            try
            {
                connection.Open();
                string sql = "select IDEquipo, Codigo, Estado, FechaAdquisicion, Observacion, IDTipoEquipamiento, IDDeposito " +
                             "from Equipo " +
                             "where IDTipoEquipamiento = @IDTipo";
                SqlCommand comando = new SqlCommand(sql, connection);
                comando.Parameters.AddWithValue("@IDTipo", idTipoEquipamiento);

                lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    Equipo e = new Equipo();
                    e.IdEquipo = Convert.ToInt32(lector["IDEquipo"]);
                    e.Codigo = lector["Codigo"].ToString();

                    string estadoString = lector["Estado"].ToString();
                    e.Estado = (EstadoEquipo)Enum.Parse(typeof(EstadoEquipo), estadoString);

                    e.FechaAdquisicion = Convert.ToDateTime(lector["FechaAdquisicion"]);

                    if (lector["Observacion"] == DBNull.Value)
                        e.Observacion = null;
                    else
                        e.Observacion = lector["Observacion"].ToString();

                    e.IdTipoEquipamiento = Convert.ToInt32(lector["IDTipoEquipamiento"]);
                    e.IdDeposito = Convert.ToInt32(lector["IDDeposito"]);

                    lista.Add(e);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar equipos por tipo: " + ex.Message);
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

        public void Modificar(Equipo equipo)
        {
            SqlConnection connection = Conexion.ObtenerConexion();
            try
            {
                connection.Open();
                string sql = @"update Equipo 
                               set Codigo = @Codigo, 
                               Estado = @Estado, 
                               FechaAdquisicion = @FechaAdquisicion, 
                               Observacion = @Observacion, 
                               IDTipoEquipamiento = @IDTipoEquipamiento, 
                               IDDeposito = @IDDeposito 
                               where IDEquipo = @IDEquipo";

                SqlCommand comando = new SqlCommand(sql, connection);
                comando.Parameters.AddWithValue("@Codigo", equipo.Codigo);
                comando.Parameters.AddWithValue("@Estado", equipo.Estado.ToString());
                comando.Parameters.AddWithValue("@FechaAdquisicion", equipo.FechaAdquisicion);

                if (string.IsNullOrWhiteSpace(equipo.Observacion))
                {
                    comando.Parameters.AddWithValue("@Observacion", DBNull.Value);
                }
                else
                {
                    comando.Parameters.AddWithValue("@Observacion", equipo.Observacion);
                }

                comando.Parameters.AddWithValue("@IDTipoEquipamiento", equipo.IdTipoEquipamiento);
                comando.Parameters.AddWithValue("@IDDeposito", equipo.IdDeposito);
                comando.Parameters.AddWithValue("@IDEquipo", equipo.IdEquipo);

                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar el equipo: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public int ObtenerCantidadDisponible(int idTipoEquipamiento, DateTime fechaInicio, DateTime fechaFin)
        {
            int cantidadDisponible = 0;
            SqlConnection connection = Conexion.ObtenerConexion();
            SqlDataReader lector = null;

            try
            {
                connection.Open();
                string sql = @"select e.IDEquipo 
                                from Equipo e
                                where e.IDTipoEquipamiento = @IDTipo
                                and e.IDEquipo not in (select ec.IDEquipo 
                                                       from Equi_DetCont ec inner join Contratacion c on ec.IDContratacion = c.IDContratacion
                                                       where c.FechaInicio <= @FechaFin and c.FechaFin >= @FechaInicio
                 )";

                SqlCommand comando = new SqlCommand(sql, connection);
                comando.Parameters.AddWithValue("@IDTipo", idTipoEquipamiento);
                comando.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                comando.Parameters.AddWithValue("@FechaFin", fechaFin);

                lector = comando.ExecuteReader();
                while (lector.Read())
                {
                    cantidadDisponible++;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al verificar disponibilidad: " + ex.Message);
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

            return cantidadDisponible;
        }
    }
}
