using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using Obligatorio.DAL.Interfaces;
using Obligatorio.Entities;

namespace Obligatorio.DAL
{
    public class DepositoDAL : IDepositoDAL
    {
        private string CONNECTION_STRING = 
            "Data Source=FRIPPCHICO\\SQLEXPRESS;Initial Catalog=ObligatorioProgramacion2;Integrated Security=True;TrustServerCertificate=True";

        public void Insertar(Deposito deposito)
        {
            SqlConnection connection = new SqlConnection(CONNECTION_STRING);
            try
            {
                connection.Open();
                string sql = @"insert into Deposito (Nombre, Direccion, Descripcion) 
                                values (@Nombre, @Direccion, @Descripcion)";
                SqlCommand comando = new SqlCommand(sql, connection);
                comando.Parameters.AddWithValue("@Nombre", deposito.Nombre);
                comando.Parameters.AddWithValue("@Direccion", deposito.Direccion);
                comando.Parameters.AddWithValue("@Descripcion", deposito.Descripcion);
                comando.ExecuteNonQuery();

            }
            catch (Exception ex) 
            {
                throw new Exception("Error al insertar depostio: " + ex.Message);
            }
            finally
            {
                if(connection.State == ConnectionState.Open)
                    connection.Close();
            }
        }

        public List<Deposito> ListarTodos()
        {
            List<Deposito> lista = new List<Deposito>();
            SqlConnection connection = new SqlConnection(CONNECTION_STRING);
            SqlDataReader lector = null;
            try
            {
                connection.Open();
                string sql = "select IdDeposito, Nombre, Direccion, Descripcion " +
                    "           from Deposito";
                SqlCommand comando = new SqlCommand(sql, connection);
                lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    Deposito d = new Deposito();
                    d.IdDeposito = Convert.ToInt32(lector["IDDeposito"]);
                    d.Nombre = lector["Nombre"].ToString();
                    d.Direccion = lector["Direccion"].ToString();
                    d.Descripcion = lector["Descripcion"].ToString();
                    lista.Add(d);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar depositos: " + ex.Message);
            }
            finally
            {
                if (lector != null && !lector.IsClosed)
                    lector.Close();
                if (connection.State == ConnectionState.Open) connection.Close();
            }
            return lista;
        }
    }
}
