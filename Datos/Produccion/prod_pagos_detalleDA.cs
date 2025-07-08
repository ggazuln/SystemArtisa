namespace Datos.Produccion
{
    using Entidades.Produccion;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class prod_pagos_detalleDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public List<prod_pagos_detalle> BuscarByID(string id_pago)
        {
            List<prod_pagos_detalle> list2;
            List<prod_pagos_detalle> list = new List<prod_pagos_detalle>();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("sp_get_pagos_detalle", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@id_pago", SqlDbType.Int, 50, "id_pago"));
            command1.Parameters[0].Value = Convert.ToInt32(id_pago);
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        list2 = list;
                        break;
                    }
                    prod_pagos_detalle item = new prod_pagos_detalle();
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    if (values[0].GetType() != typeof(DBNull))
                    {
                        item.id_pago = Convert.ToInt32(values[0].ToString());
                    }
                    if (values[1].GetType() != typeof(DBNull))
                    {
                        item.id_orden_trabajo = Convert.ToInt32(values[1].ToString());
                    }
                    if (values[2].GetType() != typeof(DBNull))
                    {
                        item.id_detalle_ot = Convert.ToInt32(values[2].ToString());
                    }
                    if (values[3].GetType() != typeof(DBNull))
                    {
                        item.estado = Convert.ToInt32(values[3].ToString());
                    }
                    list.Add(item);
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
            return list2;
        }

        public bool insertupdatePagosDetalle(prod_pagos_detalle entPagosDet)
        {
            bool flag;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_insertorupdate_pagosdetalle", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id_pago", SqlDbType.BigInt)
                {
                    SourceColumn = "id_pago"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entPagosDet.id_pago;
                parameter = new SqlParameter("@id_orden_trabajo", SqlDbType.BigInt)
                {
                    SourceColumn = "id_orden_trabajo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entPagosDet.id_orden_trabajo;
                parameter = new SqlParameter("@id_detalle_ot", SqlDbType.BigInt)
                {
                    SourceColumn = "id_detalle_ot"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entPagosDet.id_detalle_ot;
                parameter = new SqlParameter("@monto", SqlDbType.Float)
                {
                    SourceColumn = "monto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entPagosDet.monto;
                parameter = new SqlParameter("@nro_factura", SqlDbType.VarChar)
                {
                    SourceColumn = "nro_factura"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entPagosDet.nro_factura;
                parameter = new SqlParameter("@nro_oc", SqlDbType.VarChar)
                {
                    SourceColumn = "nro_oc"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entPagosDet.nro_oc;
                parameter = new SqlParameter("@estado", SqlDbType.Int)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entPagosDet.estado;
                parameter = new SqlParameter("@id_retorno", SqlDbType.BigInt)
                {
                    SourceColumn = "id_retorno"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = 0;
                command2.Parameters[7].Direction = ParameterDirection.Output;
                command2.ExecuteNonQuery();
                flag = command2.Parameters["@id_retorno"].Value.ToString() != "";
            }
            catch (Exception exception1)
            {
                string message = exception1.Message;
                flag = false;
            }
            finally
            {
                connection.Close();
            }
            return flag;
        }

        public DataTable ObtenerDetalleById(string id)
        {
            DataTable dataTable = new DataTable();
            SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString);
            SqlCommand selectCommand = new SqlCommand
            {
                CommandType = CommandType.StoredProcedure,
                CommandText = "sp_get_detalle_pagos",
                Connection = connection
            };
            int num = Convert.ToInt32(id);
            SqlParameter parameter = new SqlParameter("@id_pago", SqlDbType.BigInt)
            {
                SourceColumn = "id_pago"
            };
            selectCommand.Parameters.Add(parameter);
            selectCommand.Parameters[0].Value = num;
            try
            {
                connection.Open();
                new SqlDataAdapter(selectCommand).Fill(dataTable);
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
                connection.Dispose();
            }
            return dataTable;
        }

        private prod_pagos_detalle ReadEntityOT(object[] obj)
        {
            prod_pagos_detalle _detalle = new prod_pagos_detalle();
            if (obj[0].GetType() != typeof(DBNull))
            {
                _detalle.id_pago = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                _detalle.id_orden_trabajo = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                _detalle.id_detalle_ot = Convert.ToInt32(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                _detalle.estado = Convert.ToInt32(obj[3].ToString());
            }
            return _detalle;
        }
    }
}

