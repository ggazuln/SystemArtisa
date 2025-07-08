namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class bod_detalleSolicitudDA
    {
        private bod_detalleSolicitud entdetSolicitud;
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public void ActualizarCantidad(bod_detalleSolicitud entDetalleSolicitud)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_actualizarCantidadSolicitud", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@Id", SqlDbType.Int)
                {
                    SourceColumn = "Id"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entDetalleSolicitud.idDetalleSolicitud;
                parameter = new SqlParameter("@cantidad", SqlDbType.Int)
                {
                    SourceColumn = "cantidad"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entDetalleSolicitud.cantidad;
                parameter = new SqlParameter("@numsolicitud", SqlDbType.Int)
                {
                    SourceColumn = "numsolicitud"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entDetalleSolicitud.numSolicitud;
                parameter = new SqlParameter("@cantSolicitada", SqlDbType.Int)
                {
                    SourceColumn = "cantSolicitada"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entDetalleSolicitud.cantSolicitada;
                parameter = new SqlParameter("@detalleGasto", SqlDbType.VarChar)
                {
                    SourceColumn = "detalleGasto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entDetalleSolicitud.detalleGasto;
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

        public bod_detalleSolicitud Buscar(int iddetalle)
        {
            bod_detalleSolicitud entdetSolicitud;
            this.entdetSolicitud = new bod_detalleSolicitud();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_BuscarDetalleSolicitudId", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int, 50, "Id"));
            command1.Parameters[0].Value = iddetalle;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        entdetSolicitud = this.entdetSolicitud;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    this.entdetSolicitud = this.ReadentDetalleSolicitud(values);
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
            return entdetSolicitud;
        }

        public bod_detalleSolicitud BuscarbycodPordidSol(string id_producto, string id_solicitud)
        {
            bod_detalleSolicitud solicitud2;
            bod_detalleSolicitud solicitud = new bod_detalleSolicitud();
            solicitud = null;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_BuscarDetalleSolicitudProdSol", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@id_producto", SqlDbType.Int, 50, "id_producto"));
            command1.Parameters[0].Value = id_producto;
            command1.Parameters.Add(new SqlParameter("@id_solicitud", SqlDbType.Int, 50, "id_solicitud"));
            command1.Parameters[1].Value = id_solicitud;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        solicitud2 = solicitud;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    solicitud = ReadentDetalle(values);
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
            return solicitud2;
        }

        public void CrearSolOT(bod_detalleSolicitud entDetallSol)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_crearDetalleSolicitudOT", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@cantidad", SqlDbType.Int)
                {
                    SourceColumn = "cantidad"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entDetallSol.cantidad;
                parameter = new SqlParameter("@cantidadBO", SqlDbType.Int)
                {
                    SourceColumn = "cantidadBO"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entDetallSol.cantidadBO;
                parameter = new SqlParameter("@codigo", SqlDbType.VarChar, 50)
                {
                    SourceColumn = "codigo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entDetallSol.codigo;
                parameter = new SqlParameter("@detalleGasto", SqlDbType.VarChar, 150)
                {
                    SourceColumn = "detalleGasto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entDetallSol.detalleGasto;
                parameter = new SqlParameter("@estado", SqlDbType.Bit, 150)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entDetallSol.estado;
                parameter = new SqlParameter("@estadoOT", SqlDbType.Bit, 150)
                {
                    SourceColumn = "estadoOT"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entDetallSol.estadoOT;
                parameter = new SqlParameter("@numSolicitud", SqlDbType.Int, 150)
                {
                    SourceColumn = "numSolicitud"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entDetallSol.numSolicitud;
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

        public string EliminarSolicitud(string idsolicitud, string iddetalleSolicitud)
        {
            string str2;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_get_Bit_SolicituddetEliminar", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idsolicitud", SqlDbType.Int)
                {
                    SourceColumn = "idsolicitud"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = idsolicitud;
                parameter = new SqlParameter("@iddetalleSolicitud", SqlDbType.VarChar)
                {
                    SourceColumn = "iddetalleSolicitud"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = iddetalleSolicitud;
                parameter = new SqlParameter("@retorno", SqlDbType.Int)
                {
                    SourceColumn = "retorno"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Direction = ParameterDirection.Output;
                command2.Parameters[2].Value = 0;
                command2.ExecuteNonQuery();
                string str = command2.Parameters["@retorno"].Value.ToString();
                if (string.IsNullOrEmpty(str))
                {
                    str = "0";
                }
                str2 = str;
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
            return str2;
        }

        public bool ExisteProductoenSolicitud(string CodProducto, string idSolicitud)
        {
            bool flag;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            try
            {
                SqlCommand command1 = new SqlCommand("Bod_get_Bit_ExistProductoSolicitud", connection);
                command1.CommandType = CommandType.StoredProcedure;
                command1.Parameters.Add(new SqlParameter("@CodProducto", SqlDbType.VarChar, 50, "CodProducto"));
                command1.Parameters[0].Value = CodProducto;
                command1.Parameters.Add(new SqlParameter("@idSolicitud", SqlDbType.VarChar, 50, "idSolicitud"));
                command1.Parameters[1].Value = idSolicitud;
                flag = command1.ExecuteReader().Read();
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
            return flag;
        }

        public void insUpdateDetalle(bod_detalleSolicitud entDetallSol)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_insUpdateDetalle", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@cantidad", SqlDbType.Int)
                {
                    SourceColumn = "cantidad"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entDetallSol.cantidad;
                parameter = new SqlParameter("@cantidadBO", SqlDbType.Int)
                {
                    SourceColumn = "cantidadBO"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entDetallSol.cantidadBO;
                parameter = new SqlParameter("@codigo", SqlDbType.VarChar, 50)
                {
                    SourceColumn = "codigo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entDetallSol.codigo;
                parameter = new SqlParameter("@detalleGasto", SqlDbType.VarChar, 150)
                {
                    SourceColumn = "detalleGasto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entDetallSol.detalleGasto;
                parameter = new SqlParameter("@estado", SqlDbType.Bit, 150)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entDetallSol.estado;
                parameter = new SqlParameter("@estadoOT", SqlDbType.Bit, 150)
                {
                    SourceColumn = "estadoOT"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entDetallSol.estadoOT;
                parameter = new SqlParameter("@numSolicitud", SqlDbType.Int, 150)
                {
                    SourceColumn = "numSolicitud"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entDetallSol.numSolicitud;
                parameter = new SqlParameter("@iddetalle", SqlDbType.Int, 150)
                {
                    SourceColumn = "iddetalle"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = entDetallSol.idDetalleSolicitud;
                parameter = new SqlParameter("@cantSalida", SqlDbType.Int, 150)
                {
                    SourceColumn = "cantSalida"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = entDetallSol.cantSalida;
                parameter = new SqlParameter("@alternativo", SqlDbType.VarChar, 300)
                {
                    SourceColumn = "alternativo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[9].Value = entDetallSol.alternativo;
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

        private static bod_detalleSolicitud ReadentDetalle(object[] obj)
        {
            bod_detalleSolicitud solicitud = new bod_detalleSolicitud();
            if (obj[0].GetType() != typeof(DBNull))
            {
                solicitud.idDetalleSolicitud = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                solicitud.cantidad = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                solicitud.detalleGasto = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                solicitud.numSolicitud = obj[3].ToString();
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                solicitud.codigo = obj[4].ToString();
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                solicitud.estado = Convert.ToBoolean(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                solicitud.estadoOT = Convert.ToBoolean(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                solicitud.cantidadBO = Convert.ToInt32(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                solicitud.cantSalida = Convert.ToInt32(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                solicitud.cantSolicitada = Convert.ToInt32(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                solicitud.producto = obj[10].ToString();
            }
            return solicitud;
        }

        private bod_detalleSolicitud ReadentDetalleSolicitud(object[] obj)
        {
            bod_detalleSolicitud solicitud = new bod_detalleSolicitud();
            if (obj[0].GetType() != typeof(DBNull))
            {
                solicitud.idDetalleSolicitud = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                solicitud.cantidad = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                solicitud.detalleGasto = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                solicitud.numSolicitud = obj[3].ToString();
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                solicitud.codigo = obj[4].ToString();
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                solicitud.estado = Convert.ToBoolean(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                solicitud.estadoOT = Convert.ToBoolean(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                solicitud.cantidadBO = Convert.ToInt32(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                solicitud.cantSalida = Convert.ToInt32(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                solicitud.cantSolicitada = Convert.ToInt32(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                solicitud.producto = obj[10].ToString();
            }
            return solicitud;
        }
    }
}

