namespace Datos.Produccion
{
    using Entidades.Produccion;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class prod_pagosDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public prod_pagos BucarbyId(string idPago)
        {
            prod_pagos _pagos2;
            prod_pagos _pagos = new prod_pagos();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("sp_get_pagos", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@id", SqlDbType.Int, 50, "id"));
            command1.Parameters[0].Value = Convert.ToInt32(idPago);
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        _pagos2 = _pagos;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    _pagos = this.ReadEntityOT(values);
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
            return _pagos2;
        }

        public string insertupdatePagos(prod_pagos entPagos)
        {
            string message;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_insertupdatePagos", connection);
                command1.CommandType = CommandType.StoredProcedure;
                int num = entPagos.id_pago;
                SqlParameter parameter = new SqlParameter("@id_pago", SqlDbType.BigInt)
                {
                    SourceColumn = "id_pago"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = num;
                parameter = new SqlParameter("@id_cliente", SqlDbType.BigInt)
                {
                    SourceColumn = "id_cliente"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entPagos.id_cliente;
                parameter = new SqlParameter("@nro_doc", SqlDbType.VarChar)
                {
                    SourceColumn = "nro_doc"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entPagos.nro_doc;
                parameter = new SqlParameter("@tipo_doc", SqlDbType.Int)
                {
                    SourceColumn = "tipo_doc"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entPagos.tipo_doc;
                parameter = new SqlParameter("@fecha_doc", SqlDbType.DateTime)
                {
                    SourceColumn = "fecha_doc"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entPagos.fecha_doc;
                parameter = new SqlParameter("@fecha_ingreso", SqlDbType.DateTime)
                {
                    SourceColumn = "fecha_ingreso"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entPagos.fecha_ingreso;
                parameter = new SqlParameter("@fecha_pago", SqlDbType.DateTime)
                {
                    SourceColumn = "fecha_pago"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entPagos.fecha_pago;
                parameter = new SqlParameter("@subtotal", SqlDbType.Float)
                {
                    SourceColumn = "subtotal"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = entPagos.subtotal;
                parameter = new SqlParameter("@impuesto", SqlDbType.Float)
                {
                    SourceColumn = "impuesto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = entPagos.impuesto;
                parameter = new SqlParameter("@total", SqlDbType.Float)
                {
                    SourceColumn = "total"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[9].Value = entPagos.total;
                parameter = new SqlParameter("@contacto", SqlDbType.VarChar)
                {
                    SourceColumn = "contacto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[10].Value = entPagos.contacto;
                parameter = new SqlParameter("@contacto_fono", SqlDbType.VarChar)
                {
                    SourceColumn = "contacto_fono"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[11].Value = entPagos.contacto_fono;
                parameter = new SqlParameter("@observaciones", SqlDbType.VarChar)
                {
                    SourceColumn = "observaciones"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[12].Value = entPagos.observaciones;
                parameter = new SqlParameter("@estado", SqlDbType.Int)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[13].Value = entPagos.estado;
                parameter = new SqlParameter("@id_retorno", SqlDbType.BigInt)
                {
                    SourceColumn = "id_retorno"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[14].Direction = ParameterDirection.Output;
                command2.Parameters[14].Value = 0;
                command2.ExecuteNonQuery();
                message = command2.Parameters["@id_retorno"].Value.ToString().ToString();
            }
            catch (Exception exception1)
            {
                message = exception1.Message;
            }
            finally
            {
                connection.Close();
            }
            return message;
        }

        private prod_pagos ReadEntityOT(object[] obj)
        {
            prod_pagos _pagos = new prod_pagos();
            if (obj[0].GetType() != typeof(DBNull))
            {
                _pagos.id_pago = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                _pagos.id_cliente = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                _pagos.nro_doc = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                _pagos.tipo_doc = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                _pagos.fecha_doc = Convert.ToDateTime(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                _pagos.fecha_ingreso = Convert.ToDateTime(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                _pagos.fecha_pago = Convert.ToDateTime(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                _pagos.subtotal = float.Parse(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                _pagos.impuesto = float.Parse(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                _pagos.total = float.Parse(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                _pagos.contacto = obj[10].ToString();
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                _pagos.contacto_fono = obj[11].ToString();
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                _pagos.observaciones = obj[12].ToString();
            }
            if (obj[13].GetType() != typeof(DBNull))
            {
                _pagos.estado = Convert.ToInt32(obj[13].ToString());
            }
            if (obj[14].GetType() != typeof(DBNull))
            {
                _pagos.cliente_nombre = obj[14].ToString();
            }
            return _pagos;
        }
    }
}

