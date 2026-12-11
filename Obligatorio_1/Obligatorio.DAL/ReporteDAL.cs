using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Obligatorio.DAL
{
    public class ReporteDAL
    {
        public DataTable ObtenerEquiposMasAlquilados()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection connection = Conexion.ObtenerConexion())
            {
                string sql = @"
                    select t.Nombre as 'Tipo de Equipo', sum(dc.Cantidad) as 'Total Unidades Alquiladas', count(dc.IDContratacion) as 'Veces Contratado'
                    from TipoEquipamiento t inner join Equipo e on t.IDTipoEquipamiento = e.IDTipoEquipamiento 
                        inner join Equi_DetCont edc on e.IDEquipo = edc.IDEquipo 
                        inner join DetalleContratacion dc on edc.IDDetalleContratacion = dc.IDDetalleContratacion and edc.IDContratacion = dc.IDContratacion
                    group by t.Nombre
                    order by 'Total Unidades Alquiladas' desc";

                SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                adapter.Fill(tabla);
            }
            return tabla;
        }

        public DataTable ObtenerContratacionesPorCliente()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection connection = Conexion.ObtenerConexion())
            {
                string sql = @"
                    select c.Nombre as 'Cliente', count(con.IDContratacion) as 'Cantidad Contrataciones', sum(con.Importe) as 'Importe Total Contratado'
                    from Cliente c
                        inner join Solicitud s on c.IDCliente = s.IDCliente
                        inner join Contratacion con on s.IDSolicitud = con.IDSolicitud
                    group by c.Nombre
                    order by 'Importe Total Contratado' desc";

                SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                adapter.Fill(tabla);
            }
            return tabla;
        }

        public DataTable ObtenerEstadoCuentas()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection connection = Conexion.ObtenerConexion())
            {
                string sql = @"
                    select con.IDContratacion as 'N° Contrato', c.Nombre as 'Cliente', con.Importe as 'Importe Total', 
                           isnull(sum(p.Importe), 0) as 'Pagos Registrados', 
                           isnull(d.CargosAdicionales, 0) as 'Cargos por Daños',
                           (con.Importe + isnull(d.CargosAdicionales, 0) - isnull(SUM(p.Importe), 0)) as 'Saldo Pendiente'
                    from Contratacion con
                    inner join Solicitud s on con.IDSolicitud = s.IDSolicitud
                    inner join Cliente c on s.IDCliente = c.IDCliente
                    left join Pagos p on con.IDContratacion = p.IDContratacion
                    left join Devolucion d on con.IDContratacion = d.IDContratacion
                    group by con.IDContratacion, c.Nombre, con.Importe, d.CargosAdicionales
                    order by 'Saldo Pendiente' desc";

                SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                adapter.Fill(tabla);
            }
            return tabla;
        }

        public DataTable ObtenerIncidenciasDevoluciones()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection connection = Conexion.ObtenerConexion())
            {
                string sql = @"
                    selec d.IDDevolucion as 'N° Devolución', con.IDContratacion as 'N° Contrato',d.Danios AS 'Daños Reportados', 
                           d.Faltantes as 'Faltantes Reportados', d.CargosAdicionales as 'Cargos Generados'
                    from Devolucion d
                    inner join Contratacion con on d.IDContratacion = con.IDContratacion
                    where d.Danios is not null or d.Faltantes is not null or d.CargosAdicionales > 0";

                SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                adapter.Fill(tabla);
            }
            return tabla;
        }

        public DataTable ObtenerDisponibilidadEquipos(DateTime fechaInicio, DateTime fechaFin)
        {
            DataTable tabla = new DataTable();
            using (SqlConnection connection = Conexion.ObtenerConexion())
            {
                string sql = @"
            select d.Nombre as 'Depósito', 
                   te.Nombre as 'Tipo de Equipo', 
                   count(e.IDEquipo) as 'Cantidad Total', 
                   isnull(sum(comprometido.Cantidad), 0) as 'Cantidad Comprometida',
                   (count(e.IDEquipo) - isnull(sum(comprometido.Cantidad), 0)) as 'Cantidad Disponible'
            from Deposito d
            inner join Equipo e on d.IDDeposito = e.IDDeposito
            inner join TipoEquipamiento te on e.IDTipoEquipamiento = te.IDTipoEquipamiento
            left join (
                select ec.IDEquipo, dc.Cantidad
                from Equi_DetCont ec
                inner join DetalleContratacion dc on ec.IDDetalleContratacion = dc.IDDetalleContratacion and ec.IDContratacion = dc.IDContratacion
                inner join Contratacion c on ec.IDContratacion = c.IDContratacion
                where c.FechaInicio <= @FechaFin and c.FechaFin >= @FechaInicio
            ) as comprometido on e.IDEquipo = comprometido.IDEquipo
            group by d.Nombre, te.Nombre
            order by d.Nombre, te.Nombre";

                SqlCommand comando = new SqlCommand(sql, connection);
                comando.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                comando.Parameters.AddWithValue("@FechaFin", fechaFin);

                SqlDataAdapter adapter = new SqlDataAdapter(comando);
                adapter.Fill(tabla);
            }
            return tabla;
        }
    }
}
