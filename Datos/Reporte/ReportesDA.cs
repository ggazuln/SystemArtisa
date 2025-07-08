namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class ReportesDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public void CierreMesBodega(int mes, int modFecha)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_Cierre_Mes", connection);
                command1.CommandType = CommandType.StoredProcedure;
                command1.CommandTimeout = 0;
                SqlParameter parameter = new SqlParameter("@mes", SqlDbType.Int)
                {
                    SourceColumn = "mes"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = mes;
                parameter = new SqlParameter("@ano", SqlDbType.Int)
                {
                    SourceColumn = "ano"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = DateTime.Now.Year;
                parameter = new SqlParameter("@modFecha", SqlDbType.Int)
                {
                    SourceColumn = "modFecha"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = modFecha;
                command2.ExecuteNonQuery();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
        }

        public string fechaEncurso()
        {
            string str;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("bod_fechaSistema", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@fecha", SqlDbType.VarChar, 10)
                {
                    SourceColumn = "fecha"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Direction = ParameterDirection.Output;
                command1.Parameters[0].Value = 0;
                command1.ExecuteNonQuery();
                str = command1.Parameters["@fecha"].Value.ToString();
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
            return str;
        }

        public bod_estadoBodega ObtenerEstadoMes(string ano)
        {
            bod_estadoBodega bodega2;
            bod_estadoBodega bodega = new bod_estadoBodega();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_EstadoCierreMes", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@ano", SqlDbType.Int, 50, "ano"));
            command1.Parameters[0].Value = ano;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        bodega2 = bodega;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    bodega = this.ReadEntityentEstado(values);
                }
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
                reader.Dispose();
            }
            return bodega2;
        }

        public DataTable ObtenerMovimientoBodega(string fechainicio, string fechafin, string salida, string ingreso, int bodega, string idcentrocosto, bool coningreso)
        {
            DataTable table2;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand selectCommand = new SqlCommand("GetMovimientoBodegas");
                selectCommand.CommandType = CommandType.StoredProcedure;
                selectCommand.Parameters.Add("@idbodega", SqlDbType.Int);
                selectCommand.Parameters["@idbodega"].Value = bodega;
                selectCommand.Parameters.Add("@ingreso", SqlDbType.VarChar);
                selectCommand.Parameters["@ingreso"].Value = Convert.ToString(ingreso);
                selectCommand.Parameters.Add("@salida", SqlDbType.VarChar);
                selectCommand.Parameters["@salida"].Value = Convert.ToString(salida);
                selectCommand.Parameters.Add("@fechaEmision", SqlDbType.VarChar);
                selectCommand.Parameters["@fechaEmision"].Value = Convert.ToString(fechainicio);
                selectCommand.Parameters.Add("@fechaEmision2", SqlDbType.VarChar);
                selectCommand.Parameters["@fechaEmision2"].Value = Convert.ToString(fechafin);
                selectCommand.Parameters.Add("@idcentroCosto", SqlDbType.VarChar);
                selectCommand.Parameters["@idcentroCosto"].Value = Convert.ToString(idcentrocosto);
                selectCommand.Parameters.Add("@coningreso", SqlDbType.Bit);
                selectCommand.Parameters["@coningreso"].Value = Convert.ToBoolean(coningreso);
                selectCommand.Connection = connection;
                DataTable dataTable = new DataTable();
                new SqlDataAdapter(selectCommand).Fill(dataTable);
                table2 = dataTable;
            }
            catch (Exception)
            {
                table2 = null;
            }
            finally
            {
                connection.Close();
            }
            return table2;
        }

        private bod_estadoBodega ReadEntityentEstado(object[] obj)
        {
            bod_estadoBodega bodega = new bod_estadoBodega();
            if (obj[0].GetType() != typeof(DBNull))
            {
                bodega.enero = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                bodega.febrero = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                bodega.marzo = Convert.ToInt32(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                bodega.abril = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                bodega.mayo = Convert.ToInt32(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                bodega.junio = Convert.ToInt32(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                bodega.julio = Convert.ToInt32(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                bodega.agosto = Convert.ToInt32(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                bodega.septiembre = Convert.ToInt32(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                bodega.octubre = Convert.ToInt32(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                bodega.noviembre = Convert.ToInt32(obj[10].ToString());
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                bodega.diciembre = Convert.ToInt32(obj[11].ToString());
            }
            return bodega;
        }

        public DataTable ReporteCompras(string desde, string hasta)
        {
            DataTable table2;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand selectCommand = new SqlCommand("Bod_ReporteComprasDate");
                selectCommand.CommandType = CommandType.StoredProcedure;
                selectCommand.Parameters.Add("@desde", SqlDbType.VarChar);
                selectCommand.Parameters["@desde"].Value = desde;
                selectCommand.Parameters.Add("@hasta", SqlDbType.VarChar);
                selectCommand.Parameters["@hasta"].Value = Convert.ToString(hasta);
                selectCommand.Connection = connection;
                DataTable dataTable = new DataTable();
                new SqlDataAdapter(selectCommand).Fill(dataTable);
                table2 = dataTable;
            }
            catch (Exception)
            {
                table2 = null;
            }
            finally
            {
                connection.Close();
            }
            return table2;
        }

        public static DataTable ReporteComprasProveedor(string fechainicio, string fechafin)
        {
            DataTable table2;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand selectCommand = new SqlCommand("LibrodeCompraProveedor");
                selectCommand.CommandType = CommandType.StoredProcedure;
                selectCommand.Parameters.Add("@desde", SqlDbType.VarChar);
                selectCommand.Parameters["@desde"].Value = Convert.ToString(fechainicio);
                selectCommand.Parameters.Add("@hasta", SqlDbType.VarChar);
                selectCommand.Parameters["@hasta"].Value = Convert.ToString(fechafin);
                selectCommand.Connection = connection;
                DataTable dataTable = new DataTable();
                new SqlDataAdapter(selectCommand).Fill(dataTable);
                table2 = dataTable;
            }
            catch (Exception)
            {
                table2 = null;
            }
            finally
            {
                connection.Close();
            }
            return table2;
        }

        public DataTable ReporteOrdenCompraNoCompletas(string desde, string hasta)
        {
            DataTable table2;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand selectCommand = new SqlCommand("Bod_OrdenCompraNoCompletas");
                selectCommand.CommandType = CommandType.StoredProcedure;
                selectCommand.Parameters.Add("@desde", SqlDbType.DateTime);
                selectCommand.Parameters["@desde"].Value = Convert.ToDateTime(desde);
                selectCommand.Parameters.Add("@hasta", SqlDbType.DateTime);
                selectCommand.Parameters["@hasta"].Value = Convert.ToDateTime(hasta);
                selectCommand.Connection = connection;
                DataTable dataTable = new DataTable();
                new SqlDataAdapter(selectCommand).Fill(dataTable);
                table2 = dataTable;
            }
            catch (Exception)
            {
                table2 = null;
            }
            finally
            {
                connection.Close();
            }
            return table2;
        }

        public DataTable ReporteRendiciones(string desde, string hasta, string rut, string idbodega, string numCaja)
        {
            DataTable table2;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                if (string.IsNullOrEmpty(numCaja))
                {
                    numCaja = "0";
                }
                connection.Open();
                SqlCommand selectCommand = new SqlCommand("Get_ReporteRendicionConductor");
                selectCommand.CommandType = CommandType.StoredProcedure;
                selectCommand.Parameters.Add("@desde", SqlDbType.VarChar);
                selectCommand.Parameters["@desde"].Value = Convert.ToString(desde);
                selectCommand.Parameters.Add("@hasta", SqlDbType.VarChar);
                selectCommand.Parameters["@hasta"].Value = Convert.ToString(hasta);
                selectCommand.Parameters.Add("@rut", SqlDbType.VarChar);
                selectCommand.Parameters["@rut"].Value = Convert.ToString(rut);
                selectCommand.Connection = connection;
                DataTable dataTable = new DataTable();
                new SqlDataAdapter(selectCommand).Fill(dataTable);
                table2 = dataTable;
            }
            catch (Exception)
            {
                table2 = null;
            }
            finally
            {
                connection.Close();
            }
            return table2;
        }

        public static DataTable ReporteResumenInforme(string fechainicio, string fechafin, string numero_viaje, string cliente, string conductor, string ruta, string camion, string rampla)
        {
            DataTable table2;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand selectCommand = new SqlCommand("ReporteResumenInforme");
                selectCommand.CommandType = CommandType.StoredProcedure;
                selectCommand.Parameters.Add("@desde", SqlDbType.VarChar);
                selectCommand.Parameters["@desde"].Value = Convert.ToString(fechainicio);
                selectCommand.Parameters.Add("@hasta", SqlDbType.VarChar);
                selectCommand.Parameters["@hasta"].Value = Convert.ToString(fechafin);
                selectCommand.Parameters.Add("@numero_viaje", SqlDbType.VarChar);
                selectCommand.Parameters["@numero_viaje"].Value = Convert.ToString(numero_viaje);
                selectCommand.Parameters.Add("@cliente", SqlDbType.VarChar);
                selectCommand.Parameters["@cliente"].Value = Convert.ToString(cliente);
                selectCommand.Parameters.Add("@conductor", SqlDbType.VarChar);
                selectCommand.Parameters["@conductor"].Value = Convert.ToString(conductor);
                selectCommand.Parameters.Add("@ruta", SqlDbType.VarChar);
                selectCommand.Parameters["@ruta"].Value = Convert.ToString(ruta);
                selectCommand.Parameters.Add("@camion", SqlDbType.VarChar);
                selectCommand.Parameters["@camion"].Value = Convert.ToString(camion);
                selectCommand.Parameters.Add("@rampla", SqlDbType.VarChar);
                selectCommand.Parameters["@rampla"].Value = Convert.ToString(rampla);
                selectCommand.Connection = connection;
                DataTable dataTable = new DataTable();
                new SqlDataAdapter(selectCommand).Fill(dataTable);
                table2 = dataTable;
            }
            catch (Exception)
            {
                table2 = null;
            }
            finally
            {
                connection.Close();
            }
            return table2;
        }

        public DataTable ReporteSolicitudes(string desde, string hasta, string tip)
        {
            DataTable table2;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand selectCommand = (tip != "Old") ? new SqlCommand("Bod_ReporteSolicitudesDateNew") : new SqlCommand("Bod_ReporteSolicitudesDate");
                selectCommand.CommandType = CommandType.StoredProcedure;
                selectCommand.Parameters.Add("@desde", SqlDbType.VarChar);
                selectCommand.Parameters["@desde"].Value = desde;
                selectCommand.Parameters.Add("@hasta", SqlDbType.VarChar);
                selectCommand.Parameters["@hasta"].Value = Convert.ToString(hasta);
                selectCommand.Connection = connection;
                DataTable dataTable = new DataTable();
                new SqlDataAdapter(selectCommand).Fill(dataTable);
                table2 = dataTable;
            }
            catch (Exception)
            {
                table2 = null;
            }
            finally
            {
                connection.Close();
            }
            return table2;
        }
    }
}

