using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using Obligatorio.DAL.Interfaces;
using Obligatorio.Entities;

namespace Obligatorio.DAL
{
    public class PagoDAL : IPagoDAL
    {
        public void Insertar(Pago pago)
        {
            SqlConnection connection = Conexion.ObtenerConexion();
            try
            {
                connection.Open();
                string sql = @"insert into Pagos (Fecha, Importe, Metodo, Observacion, IDContratacion) 
                               values (@Fecha, @Importe, @Metodo, @Observacion, @IDContratacion)";

                SqlCommand comando = new SqlCommand(sql, connection);
                comando.Parameters.AddWithValue("@Fecha", pago.Fecha);
                comando.Parameters.AddWithValue("@Importe", pago.Importe);
                comando.Parameters.AddWithValue("@Metodo", pago.Metodo);
                comando.Parameters.AddWithValue("@Observacion", pago.Observacion ?? (object)DBNull.Value);
                comando.Parameters.AddWithValue("@IDContratacion", pago.IdContratacion);

                comando.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar el pago: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        public List<Pago> ListarPorContratacion(int idContratacion)
        {
            List<Pago> lista = new List<Pago>();
            SqlConnection connection = Conexion.ObtenerConexion();
            SqlDataReader lector = null;

            try
            {
                connection.Open();
                string sql = "select IDPago, Fecha, Importe, Metodo, Observacion, IDContratacion " +
                    "         from Pagos " +
                    "         where IDContratacion = @IDContratacion";
                SqlCommand comando = new SqlCommand(sql, connection);
                comando.Parameters.AddWithValue("@IDContratacion", idContratacion);

                lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    Pago p = new Pago();
                    p.IdPago = Convert.ToInt32(lector["IDPago"]);
                    p.Fecha = Convert.ToDateTime(lector["Fecha"]);
                    p.Importe = Convert.ToDecimal(lector["Importe"]);
                    p.Metodo = lector["Metodo"].ToString();
                    p.Observacion = lector["Observacion"].ToString();
                    p.IdContratacion = Convert.ToInt32(lector["IDContratacion"]);

                    lista.Add(p);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar pagos: " + ex.Message);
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
