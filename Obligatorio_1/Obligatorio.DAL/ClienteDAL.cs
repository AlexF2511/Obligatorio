using System.Data;
using Microsoft.Data.SqlClient;
using Obligatorio.DAL.Interfaces;
using Obligatorio.Entities;

namespace Obligatorio.DAL
{
    public class ClienteDAL : IClienteDAL
    {
        public void Insertar(Cliente cliente)
        {
            SqlConnection connection = Conexion.ObtenerConexion();

            try
            {
                connection.Open();
                string sql = @"insert into Cliente (Nombre, Documento, Telefono, Email, Direccion, IDTipoCliente, Activo)
                                values (@Nombre, @Documento, @Telefono, @Email, @Direccion, @IDTipoCliente, @Activo)";
                SqlCommand comando = new SqlCommand(sql, connection);
                comando.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                comando.Parameters.AddWithValue("@Documento", cliente.Documento);
                comando.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                comando.Parameters.AddWithValue("@Email", cliente.Email);
                comando.Parameters.AddWithValue("@Direccion", cliente.Direccion);
                comando.Parameters.AddWithValue("@IDTipoCliente", cliente.IdTipoCliente);
                comando.Parameters.AddWithValue("@Activo", cliente.Activo);

                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar en la base de datos: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public List<Cliente> ListarTodos()
        {
            List<Cliente> lista = new List<Cliente>();
            SqlConnection connection = Conexion.ObtenerConexion();
            SqlDataReader lector = null;

            try
            {
                connection.Open();
                string sql = "select IDCliente, Nombre, Documento, Telefono, Email, Direccion, IDTipoCliente, Activo " +
                    "         from Cliente";
                SqlCommand comando = new SqlCommand(sql, connection);

                lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    Cliente c = new Cliente();
                    c.IdCliente = Convert.ToInt32(lector["IDCliente"]);
                    c.Nombre = lector["Nombre"].ToString();
                    c.Documento = lector["Documento"].ToString();
                    c.Telefono = lector["Telefono"].ToString();
                    c.Email = lector["Email"].ToString();
                    c.Direccion = lector["Direccion"].ToString();
                    c.IdTipoCliente = Convert.ToInt32(lector["IDTipoCliente"]);
                    c.Activo = Convert.ToBoolean(lector["Activo"]);

                    lista.Add(c);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar clientes: " + ex.Message);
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

        public void Desactivar(int idCliente)
        {
            SqlConnection connection = Conexion.ObtenerConexion();
            try
            {
                connection.Open();
                string sql = "update Cliente " +
                    "         set Activo = 0 " +
                    "         where IDCliente = @IDCliente";

                SqlCommand comando = new SqlCommand(sql, connection);
                comando.Parameters.AddWithValue("@IDCliente", idCliente);

                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al desactivar al cliente: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public void Modificar(Cliente cliente)
        {
            SqlConnection connection = Conexion.ObtenerConexion();
            try
            {
                connection.Open();
                string sql = @"update Cliente 
                               set Nombre = @Nombre, 
                               Documento = @Documento, 
                               Telefono = @Telefono, 
                               Email = @Email, 
                               Direccion = @Direccion, 
                               IDTipoCliente = @IDTipoCliente, 
                               Activo = @Activo 
                               where IDCliente = @IDCliente";
                SqlCommand comando = new SqlCommand(sql, connection);
                comando.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                comando.Parameters.AddWithValue("@Documento", cliente.Documento);
                comando.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                comando.Parameters.AddWithValue("@Email", cliente.Email);
                comando.Parameters.AddWithValue("@Direccion", cliente.Direccion);
                comando.Parameters.AddWithValue("@IDTipoCliente", cliente.IdTipoCliente);
                comando.Parameters.AddWithValue("@Activo", cliente.Activo);
                comando.Parameters.AddWithValue("@IDCliente", cliente.IdCliente);
                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar al cliente: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public Cliente ObtenerPorId(int idCliente)
        {
            Cliente cliente = null;
            SqlConnection connection = Conexion.ObtenerConexion();
            SqlDataReader lector = null;

            try
            {
                connection.Open();
                string sql = "select IDCliente, Nombre, Documento, Telefono, Email, Direccion, IDTipoCliente, Activo " +
                             "from Cliente " +
                             "where IDCliente = @IDCliente";
                SqlCommand comando = new SqlCommand(sql, connection);
                comando.Parameters.AddWithValue("@IDCliente", idCliente);

                lector = comando.ExecuteReader();
                if (lector.Read())
                {
                    cliente = new Cliente();
                    cliente.IdCliente = Convert.ToInt32(lector["IDCliente"]);
                    cliente.Nombre = lector["Nombre"].ToString();
                    cliente.Documento = lector["Documento"].ToString();
                    cliente.Telefono = lector["Telefono"].ToString();
                    cliente.Email = lector["Email"].ToString();
                    cliente.Direccion = lector["Direccion"].ToString();
                    cliente.IdTipoCliente = Convert.ToInt32(lector["IDTipoCliente"]);
                    cliente.Activo = Convert.ToBoolean(lector["Activo"]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener al cliente: " + ex.Message);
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

            return cliente;
        }
    }
}