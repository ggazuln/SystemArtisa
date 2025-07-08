namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class bod_ordenMovDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public void Actualizar(bod_OdenMov entOrdenMov)
        {
            throw new NotImplementedException();
        }

        public void ActualizarOrdenCompra(int p)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_actualizarOrdenMovimiento", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idOrden_Compra", SqlDbType.Int)
                {
                    SourceColumn = "idOrden_Compra"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = p;
                command1.ExecuteNonQuery();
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

        public void ActualizarOrdenMovimiento(int p)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_actualizarOrdenMovimiento", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idOrden_Compra", SqlDbType.Int)
                {
                    SourceColumn = "idOrden_Compra"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = p;
                command1.ExecuteNonQuery();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
        }

        public bod_OdenMov BuscarbyId(string idOrdenMov)
        {
            bod_OdenMov mov2;
            bod_OdenMov mov = new bod_OdenMov();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_BuscarOrdenMovimiento", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@idOC", SqlDbType.Int, 50, "@idOC"));
            command1.Parameters[0].Value = idOrdenMov;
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
                    mov = this.ReadentOrdenMovimiento(values);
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
            return mov2;
        }

        public bod_OdenMov BuscarbynumSolicitud(string tipo, string numSolicitud)
        {
            bod_OdenMov mov2;
            bod_OdenMov mov = new bod_OdenMov();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_BuscarOrdenMovimientobyNum", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@numsolicitud", SqlDbType.Int, 50, "@numsolicitud"));
            command1.Parameters[0].Value = numSolicitud;
            command1.Parameters.Add(new SqlParameter("@tipoDoc", SqlDbType.Int, 50, "@tipoDoc"));
            command1.Parameters[1].Value = tipo;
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
                    mov = this.ReadentOrdenMovimiento(values);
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
            return mov2;
        }

        public int Creara(int numsolicitud, int numsalida)
        {
            int num;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_CreaOM", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idOrdenMovimiento", SqlDbType.Int)
                {
                    SourceColumn = "idOrdenMovimiento"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Direction = ParameterDirection.Output;
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = 0;
                parameter = new SqlParameter("@numsolicitud", SqlDbType.Int)
                {
                    SourceColumn = "numsolicitud"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = numsolicitud;
                parameter = new SqlParameter("@idsalida", SqlDbType.Int)
                {
                    SourceColumn = "idsalida"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = numsalida;
                command2.ExecuteNonQuery();
                num = Convert.ToInt32(command2.Parameters["@idOrdenMovimiento"].Value);
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
            return num;
        }

        public int insUpdOrdenMov(bod_OdenMov entOrdenCompra)
        {
            int num;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_insertUpdateOM", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idOrden_Compra", SqlDbType.Int)
                {
                    SourceColumn = "idOrden_Compra"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Direction = ParameterDirection.Output;
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = 0;
                parameter = new SqlParameter("@numSolicitud", SqlDbType.VarChar)
                {
                    Size = 50,
                    SourceColumn = "numSolicitud"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entOrdenCompra.numSolicitud;
                parameter = new SqlParameter("@fechaEmision", SqlDbType.VarChar)
                {
                    Size = 13,
                    SourceColumn = "fechaEmision"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entOrdenCompra.fechaEmision;
                parameter = new SqlParameter("@tipoOrden", SqlDbType.Int)
                {
                    SourceColumn = "tipoOrden"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entOrdenCompra.tipoOrdenMovimiento;
                parameter = new SqlParameter("@descripcion", SqlDbType.VarChar)
                {
                    Size = 150,
                    SourceColumn = "descripcion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entOrdenCompra.descripcion;
                parameter = new SqlParameter("@idUsuario", SqlDbType.Int)
                {
                    SourceColumn = "idUsuario"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entOrdenCompra.idUsuario;
                parameter = new SqlParameter("@estado", SqlDbType.Int)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entOrdenCompra.estado;
                parameter = new SqlParameter("@idProveedor", SqlDbType.Int)
                {
                    SourceColumn = "idProveedor"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = entOrdenCompra.idProveedor;
                parameter = new SqlParameter("@idbodega", SqlDbType.Int)
                {
                    SourceColumn = "idbodega"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = entOrdenCompra.idbodega;
                parameter = new SqlParameter("@idOC", SqlDbType.Int)
                {
                    SourceColumn = "idOC"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[9].Value = entOrdenCompra.idOrdenMovimiento;
                parameter = new SqlParameter("@neto", SqlDbType.Decimal)
                {
                    SourceColumn = "neto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[10].Value = entOrdenCompra.neto;
                parameter = new SqlParameter("@descuento", SqlDbType.Decimal)
                {
                    SourceColumn = "descuento"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[11].Value = entOrdenCompra.descuento;
                parameter = new SqlParameter("@porcentajedescuento", SqlDbType.Decimal)
                {
                    SourceColumn = "porcentajedescuento"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[12].Value = entOrdenCompra.porcentajedescuento;
                parameter = new SqlParameter("@subtotal", SqlDbType.Decimal)
                {
                    SourceColumn = "subtotal"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[13].Value = entOrdenCompra.idbodega;
                parameter = new SqlParameter("@iva", SqlDbType.Decimal)
                {
                    SourceColumn = "iva"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[14].Value = entOrdenCompra.iva;
                parameter = new SqlParameter("@total", SqlDbType.Decimal)
                {
                    SourceColumn = "total"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[15].Value = entOrdenCompra.total;
                command2.ExecuteNonQuery();
                num = Convert.ToInt32(command2.Parameters["@idOrden_Compra"].Value);
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
            return num;
        }

        private bod_OdenMov ReadentOrdenMovimiento(object[] obj)
        {
            bod_OdenMov mov = new bod_OdenMov();
            if (obj[0].GetType() != typeof(DBNull))
            {
                mov.idOrdenMovimiento = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                mov.descripcion = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                mov.descuento = Convert.ToDecimal(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                mov.estado = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                mov.estadodes = obj[4].ToString();
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                mov.fechaEmision = obj[5].ToString();
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                mov.idbodega = Convert.ToInt32(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                mov.idUsuario = Convert.ToInt32(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                mov.iva = Convert.ToDecimal(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                mov.neto = Convert.ToDecimal(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                mov.numFactura = obj[10].ToString();
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                mov.numSolicitud = obj[11].ToString();
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                mov.porcentajedescuento = Convert.ToDecimal(obj[12].ToString());
            }
            if (obj[13].GetType() != typeof(DBNull))
            {
                mov.idProveedor = Convert.ToInt32(obj[13].ToString());
            }
            if (obj[14].GetType() != typeof(DBNull))
            {
                mov.subtotal = Convert.ToDecimal(obj[14].ToString());
            }
            if (obj[15].GetType() != typeof(DBNull))
            {
                mov.total = Convert.ToDecimal(obj[15].ToString());
            }
            if (obj[0x10].GetType() != typeof(DBNull))
            {
                mov.tipoOrdenMovimiento = Convert.ToInt32(obj[0x10].ToString());
            }
            if (obj[0x11].GetType() != typeof(DBNull))
            {
                mov.usuario = obj[0x11].ToString();
            }
            return mov;
        }
    }
}

