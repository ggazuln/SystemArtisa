namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class prod_orden_trabajoDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public string AnularViaje(string idOT)
        {
            string str;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_AnularViajebyId", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idOT", SqlDbType.Int)
                {
                    SourceColumn = "idOT"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = idOT;
                parameter = new SqlParameter("@retorno", SqlDbType.VarChar, 100)
                {
                    SourceColumn = "retorno"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Direction = ParameterDirection.Output;
                command2.Parameters[1].Value = "ok";
                command2.ExecuteNonQuery();
                str = command2.Parameters["@retorno"].Value.ToString();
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

        public prod_orden_trabajo BucarbyId(string idOT)
        {
            prod_orden_trabajo _trabajo2;
            prod_orden_trabajo _trabajo = new prod_orden_trabajo();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("prod_get_OrdenTrabajobyID", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@id", SqlDbType.Int, 50, "id"));
            command1.Parameters[0].Value = Convert.ToInt32(idOT);
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        _trabajo2 = _trabajo;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    _trabajo = this.ReadEntityOT(values);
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
            return _trabajo2;
        }

        public string insertupdateOrdenTrabajo(prod_orden_trabajo entOT)
        {
            string message;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_insertupdateOrdenTrabajo", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id", SqlDbType.Int)
                {
                    SourceColumn = "id"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Direction = ParameterDirection.Output;
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entOT.id_orden_trabajo;
                parameter = new SqlParameter("@fechacreacion", SqlDbType.VarChar)
                {
                    SourceColumn = "fechacreacion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entOT.fechacreacion;
                parameter = new SqlParameter("@id_camion", SqlDbType.Int)
                {
                    SourceColumn = "id_camion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entOT.id_camion;
                parameter = new SqlParameter("@id_conductor", SqlDbType.Int)
                {
                    SourceColumn = "id_conductor"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entOT.id_conductor;
                parameter = new SqlParameter("@fecha_salida", SqlDbType.VarChar)
                {
                    SourceColumn = "fecha_salida"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entOT.fecha_salida;
                parameter = new SqlParameter("@kilometro_salida", SqlDbType.Decimal)
                {
                    SourceColumn = "kilometro_salida"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entOT.kilometro_salida;
                parameter = new SqlParameter("@id_rampla", SqlDbType.Int)
                {
                    SourceColumn = "id_rampla"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entOT.id_rampla;
                parameter = new SqlParameter("@hora_salida", SqlDbType.VarChar)
                {
                    SourceColumn = "hora_salida"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = entOT.hora_salida;
                parameter = new SqlParameter("@estado", SqlDbType.Int)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = entOT.estado;
                parameter = new SqlParameter("@licencia_conductor", SqlDbType.VarChar)
                {
                    SourceColumn = "licencia_conductor"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[9].Value = entOT.licencia_conductor;
                parameter = new SqlParameter("@rev_tecnica_camion", SqlDbType.VarChar)
                {
                    SourceColumn = "rev_tecnica_camion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[10].Value = entOT.rev_tecnica_camion;
                parameter = new SqlParameter("@usuario_creador", SqlDbType.Int)
                {
                    SourceColumn = "usuario_creador"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[11].Value = entOT.usuario_creador;
                parameter = new SqlParameter("@id_registro", SqlDbType.Int)
                {
                    SourceColumn = "id_registro"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[12].Value = entOT.id_orden_trabajo;
                parameter = new SqlParameter("@detalle", SqlDbType.VarChar)
                {
                    SourceColumn = "detalle"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[13].Value = entOT.detalle;
                parameter = new SqlParameter("@rev_tecnica_rampla", SqlDbType.VarChar)
                {
                    SourceColumn = "@rev_tecnica_rampla"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[14].Value = entOT.rev_tecnica_rampla;
                command2.ExecuteNonQuery();
                message = command2.Parameters["@id"].Value.ToString();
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

        private prod_orden_trabajo ReadEntityOT(object[] obj)
        {
            prod_orden_trabajo _trabajo = new prod_orden_trabajo();
            if (obj[0].GetType() != typeof(DBNull))
            {
                _trabajo.id_orden_trabajo = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                _trabajo.fechacreacion = Convert.ToDateTime(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                _trabajo.camion = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                _trabajo.conductor = obj[3].ToString();
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                _trabajo.estado = Convert.ToInt32(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                _trabajo.fecha_salida = Convert.ToDateTime(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                _trabajo.hora_salida = obj[6].ToString();
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                _trabajo.id_camion = Convert.ToInt32(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                _trabajo.id_conductor = Convert.ToInt32(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                _trabajo.id_rampla = Convert.ToInt32(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                _trabajo.kilometro_salida = Convert.ToDecimal(obj[10].ToString());
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                _trabajo.licencia_conductor = obj[11].ToString();
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                _trabajo.rampla = obj[12].ToString();
            }
            if (obj[13].GetType() != typeof(DBNull))
            {
                _trabajo.rev_tecnica_camion = obj[13].ToString();
            }
            if (obj[14].GetType() != typeof(DBNull))
            {
                _trabajo.rev_tecnica_rampla = obj[14].ToString();
            }
            if (obj[15].GetType() != typeof(DBNull))
            {
                _trabajo.usuario_creador = Convert.ToInt32(obj[15].ToString());
            }
            if (obj[0x10].GetType() != typeof(DBNull))
            {
                _trabajo.detalle = obj[0x10].ToString();
            }
            if (obj[0x11].GetType() != typeof(DBNull))
            {
                _trabajo.rut_conductor = obj[0x11].ToString();
            }
            return _trabajo;
        }
    }
}

