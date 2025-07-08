namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class bod_DetalleOrdenMovDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public void Actualizar(bod_detalleOrdenMov detOC)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            try
            {
                SqlCommand command1 = new SqlCommand("Bod_actualizardetalleOrdenMov", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@cantidadSolicitada", SqlDbType.Int)
                {
                    SourceColumn = "cantidadSolicitada"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = detOC.cantidadSolicitada;
                parameter = new SqlParameter("@candidadRecepcionada", SqlDbType.Int)
                {
                    SourceColumn = "candidadRecepcionada"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = detOC.candidadRecepcionada;
                parameter = new SqlParameter("@precioneto", SqlDbType.Decimal, 150)
                {
                    SourceColumn = "precioneto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = detOC.precioneto;
                parameter = new SqlParameter("@preciounitario", SqlDbType.Decimal)
                {
                    SourceColumn = "preciounitario"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = detOC.preciounitario;
                parameter = new SqlParameter("@descuento", SqlDbType.Decimal)
                {
                    SourceColumn = "descuento"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = detOC.descuento;
                parameter = new SqlParameter("@total", SqlDbType.Decimal)
                {
                    SourceColumn = "total"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = detOC.total;
                parameter = new SqlParameter("@iva", SqlDbType.Decimal)
                {
                    SourceColumn = "iva"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = detOC.iva;
                parameter = new SqlParameter("@Id", SqlDbType.Int)
                {
                    SourceColumn = "Id"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = detOC.Id;
                command2.ExecuteNonQuery();
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
        }

        public string ActualizarMovimiento(int cantidad, decimal valor, int id)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command = new SqlCommand("Bod_ActualizarMovimiento", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            try
            {
                SqlParameter parameter = new SqlParameter("@cantidad", SqlDbType.Int)
                {
                    SourceColumn = "cantidad"
                };
                command.Parameters.Add(parameter);
                command.Parameters[0].Value = cantidad;
                parameter = new SqlParameter("@valor", SqlDbType.Decimal)
                {
                    SourceColumn = "valor"
                };
                command.Parameters.Add(parameter);
                command.Parameters[1].Value = valor;
                parameter = new SqlParameter("@id", SqlDbType.Int)
                {
                    SourceColumn = "id"
                };
                command.Parameters.Add(parameter);
                command.Parameters[2].Value = id;
                command.ExecuteNonQuery();
            }
            catch (Exception exception1)
            {
                return exception1.Message.ToString();
            }
            finally
            {
                connection.Close();
            }
            return "Datos Actualizados Correctamente";
        }

        public bod_detalleOrdenMov BuscarbyId(int idOCDet)
        {
            bod_detalleOrdenMov mov2;
            bod_detalleOrdenMov mov = new bod_detalleOrdenMov();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_BuscarDetalleOrdenMov", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int, 50, "Id"));
            command1.Parameters[0].Value = idOCDet;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        mov2 = mov;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    mov = ReadEntityDetalleOrdenMovimiento(values);
                }
            }
            catch (Exception)
            {
                mov2 = mov;
            }
            finally
            {
                connection.Close();
            }
            return mov2;
        }

        public bod_detalleOrdenMov BuscarbyidProductoidOC(int idproducto, int idOC)
        {
            bod_detalleOrdenMov mov2;
            bod_detalleOrdenMov mov = new bod_detalleOrdenMov();
            mov = null;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_BuscarDetalleMovByProdOC", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@idproducto", SqlDbType.Int, 50, "idproducto"));
            command1.Parameters[0].Value = idproducto;
            command1.Parameters.Add(new SqlParameter("@idOC", SqlDbType.Int, 50, "idOC"));
            command1.Parameters[1].Value = idOC;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        mov2 = mov;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    mov = ReadEntityDetalleOrdenMovimiento(values);
                }
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
            return mov2;
        }

        public void Crear(bod_detalleOrdenMov det)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command = new SqlCommand("Bod_crearDetalleOrdenMovimiento", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            try
            {
                SqlParameter parameter = new SqlParameter("@idProducto", SqlDbType.Int)
                {
                    SourceColumn = "idProducto"
                };
                command.Parameters.Add(parameter);
                command.Parameters[0].Value = det.idProducto;
                parameter = new SqlParameter("@idOC", SqlDbType.Int)
                {
                    SourceColumn = "idOC"
                };
                command.Parameters.Add(parameter);
                command.Parameters[1].Value = det.idOC;
                parameter = new SqlParameter("@idSolicitud", SqlDbType.Int)
                {
                    SourceColumn = "idSolicitud"
                };
                command.Parameters.Add(parameter);
                command.Parameters[2].Value = det.idSolicitud;
                parameter = new SqlParameter("@preciounitario", SqlDbType.Decimal)
                {
                    SourceColumn = "preciounitario"
                };
                command.Parameters.Add(parameter);
                command.Parameters[3].Value = det.preciounitario;
                parameter = new SqlParameter("@precioneto", SqlDbType.Decimal)
                {
                    SourceColumn = "precioneto"
                };
                command.Parameters.Add(parameter);
                command.Parameters[4].Value = det.precioneto;
                parameter = new SqlParameter("@descuento", SqlDbType.Decimal)
                {
                    SourceColumn = "descuento"
                };
                command.Parameters.Add(parameter);
                command.Parameters[5].Value = det.descuento;
                parameter = new SqlParameter("@iva", SqlDbType.Decimal)
                {
                    SourceColumn = "iva"
                };
                command.Parameters.Add(parameter);
                command.Parameters[6].Value = det.iva;
                parameter = new SqlParameter("@total", SqlDbType.Decimal)
                {
                    SourceColumn = "total"
                };
                command.Parameters.Add(parameter);
                command.Parameters[7].Value = det.total;
                parameter = new SqlParameter("@estado", SqlDbType.Bit)
                {
                    SourceColumn = "estado"
                };
                command.Parameters.Add(parameter);
                command.Parameters[8].Value = det.estado;
                parameter = new SqlParameter("@editar", SqlDbType.Bit)
                {
                    SourceColumn = "editar"
                };
                command.Parameters.Add(parameter);
                command.Parameters[9].Value = det.editar;
                parameter = new SqlParameter("@cantidadSolicitada", SqlDbType.Int)
                {
                    SourceColumn = "cantidadSolicitada"
                };
                command.Parameters.Add(parameter);
                command.Parameters[10].Value = det.cantidadSolicitada;
                parameter = new SqlParameter("@candidadRecepcionada", SqlDbType.Int)
                {
                    SourceColumn = "candidadRecepcionada"
                };
                command.Parameters.Add(parameter);
                command.Parameters[11].Value = det.candidadRecepcionada;
                command.ExecuteNonQuery();
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
        }

        private static bod_detalleOrdenMov ReadEntityDetalleOrdenMovimiento(object[] obj)
        {
            bod_detalleOrdenMov mov = new bod_detalleOrdenMov();
            if (obj[0].GetType() != typeof(DBNull))
            {
                mov.Id = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                mov.idProducto = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                mov.idOC = Convert.ToInt32(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                mov.idSolicitud = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                mov.preciounitario = Convert.ToDecimal(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                mov.precioneto = Convert.ToDecimal(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                mov.descuento = Convert.ToDecimal(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                mov.iva = Convert.ToDecimal(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                mov.total = Convert.ToDecimal(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                mov.estado = Convert.ToBoolean(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                mov.editar = Convert.ToBoolean(obj[10].ToString());
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                mov.cantidadSolicitada = Convert.ToInt32(obj[11].ToString());
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                mov.candidadRecepcionada = Convert.ToInt32(obj[12].ToString());
            }
            return mov;
        }
    }
}

