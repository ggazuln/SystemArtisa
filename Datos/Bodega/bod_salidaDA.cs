namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.SqlClient;

    public class bod_salidaDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public string ActivarSalida(string idsalida)
        {
            string str;
            try
            {
                SqlConnection connection = new SqlConnection(cadenaConexion);
                try
                {
                    connection.Open();
                    SqlCommand command1 = new SqlCommand("Bod_ActivarSalidabyId", connection);
                    command1.CommandType = CommandType.StoredProcedure;
                    SqlParameter parameter = new SqlParameter("@idsalida", SqlDbType.Int)
                    {
                        SourceColumn = "idsalida"
                    };
                    command1.Parameters.Add(parameter);
                    SqlCommand command2 = command1;
                    command2.Parameters[0].Value = idsalida;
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
            }
            catch (Exception exception2)
            {
                throw exception2;
            }
            return str;
        }

        public void ActualizarEstado(bool estado, int idsalida)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_actualizarEstadoSalida", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@estado", SqlDbType.Bit)
                {
                    SourceColumn = "estado"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = estado;
                parameter = new SqlParameter("@idsalida", SqlDbType.Int)
                {
                    SourceColumn = "idsalida"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = idsalida;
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

        public void ActualizarSalida(bod_Salida salida, int reintento )
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_actualizarSalida", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idSalida", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idSalida"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = salida.idSalida;
                parameter = new SqlParameter("@idBodega", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idBodega"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = salida.idbodega;
                parameter = new SqlParameter("@idEstado", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idEstado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = salida.idEstado;
                parameter = new SqlParameter("@idDocumento", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idDocumento"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = salida.idDocumento;
                parameter = new SqlParameter("@idMovimiento", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idMovimiento"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = salida.idMovimiento;
                parameter = new SqlParameter("@idUsuarioCreador", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idUsuarioCreador"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = salida.idUsuarioCreador;
                parameter = new SqlParameter("@idUsuario", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idUsuario"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = salida.idUsuario;
                parameter = new SqlParameter("@NroDocumento", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "NroDocumento"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = salida.numeroDocumento;
                parameter = new SqlParameter("@descripcion", SqlDbType.VarChar)
                {
                    Size = 250,
                    SourceColumn = "descripcion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = salida.Descripcion;
                parameter = new SqlParameter("@fecha", SqlDbType.VarChar)
                {
                    Size = 250,
                    SourceColumn = "fecha"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[9].Value = salida.fechaEmision;
                parameter = new SqlParameter("@numSolicitud", SqlDbType.Int)
                {
                    SourceColumn = "numSolicitud"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[10].Value = salida.numSolicitud;
                parameter = new SqlParameter("@ingreso", SqlDbType.Int)
                {
                    SourceColumn = "ingreso"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[11].Value = salida.ingreso;
                command2.ExecuteNonQuery();
            }
            catch (Exception exception1)
            {
                if (reintento == 0)
                    ActualizarSalida(salida, 1);
                else
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
        }

        public string AnularSalida(string idsalida,int usuario )
        {
            string str;
            try
            {
                SqlConnection connection = new SqlConnection(cadenaConexion);
                try
                {
                    connection.Open();
                    SqlCommand command1 = new SqlCommand("Bod_AnularSalidabyId", connection);
                    command1.CommandType = CommandType.StoredProcedure;
                    SqlParameter parameter = new SqlParameter("@idsalida", SqlDbType.Int)
                    {
                        SourceColumn = "idsalida"
                    };
                    command1.Parameters.Add(parameter);
                    SqlCommand command2 = command1;
                    command2.Parameters[0].Value = idsalida;
                    parameter = new SqlParameter("@retorno", SqlDbType.VarChar, 100)
                    {
                        SourceColumn = "retorno"
                    };
                    command2.Parameters.Add(parameter);
                    command2.Parameters[1].Direction = ParameterDirection.Output;
                    command2.Parameters[1].Value = "ok";

                  
                    parameter = new SqlParameter("@idusuario", SqlDbType.Int)
                    {
                        Size = 50,
                        SourceColumn = "idusuario"
                    };
                    command2.Parameters.Add(parameter);
                    command2.Parameters[2].Value = usuario;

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
            }
            catch (Exception exception2)
            {
                throw exception2;
            }
            return str;
        }

        public bod_Salida BuscarbyIDSalida(int idSalida)
        {
            bod_Salida salida2;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            bod_Salida salida = new bod_Salida();
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_BuscarSalidabyID", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idSalida", SqlDbType.Int)
                {
                    SourceColumn = "idSalida"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = idSalida;
                SqlDataReader reader = command1.ExecuteReader();
                while (true)
                {
                    if (!reader.Read())
                    {
                        salida2 = salida;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    salida = ReadEntitySalida(values);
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
            return salida2;
        }

        public void CheckSalidaDetalle(int iddetalle, bool chk)
        {
            try
            {
                SqlConnection connection = new SqlConnection(cadenaConexion);
                try
                {
                    connection.Open();
                    SqlCommand command1 = new SqlCommand("bod_checkDetallaSalida", connection);
                    command1.CommandType = CommandType.StoredProcedure;
                    SqlParameter parameter = new SqlParameter("@iddetalle", SqlDbType.Int)
                    {
                        SourceColumn = "iddetalle"
                    };
                    command1.Parameters.Add(parameter);
                    SqlCommand command2 = command1;
                    command2.Parameters[0].Value = iddetalle;
                    parameter = new SqlParameter("@estado", SqlDbType.Int)
                    {
                        SourceColumn = "estado"
                    };
                    command2.Parameters.Add(parameter);
                    command2.Parameters[1].Value = chk;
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
            catch (Exception exception2)
            {
                throw exception2;
            }
        }

        public void CrearSalida(out int idsalida, bod_Salida entSalida)
        {
            idsalida = 0;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand("Bod_CreaNuevSalida", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter parameter = new SqlParameter("@idSalida", SqlDbType.Int)
                {
                    SourceColumn = "idSalida"
                };
                command.Parameters.Add(parameter);
                command.Parameters[0].Direction = ParameterDirection.Output;
                command.Parameters[0].Value = 0;
                parameter = new SqlParameter("@idBodega", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idBodega"
                };
                command.Parameters.Add(parameter);
                command.Parameters[1].Value = entSalida.idbodega;
                parameter = new SqlParameter("@idEstado", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idEstado"
                };
                command.Parameters.Add(parameter);
                command.Parameters[2].Value = entSalida.idEstado;
                parameter = new SqlParameter("@idDocumento", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idDocumento"
                };
                command.Parameters.Add(parameter);
                command.Parameters[3].Value = entSalida.idDocumento;
                parameter = new SqlParameter("@idMovimiento", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idMovimiento"
                };
                command.Parameters.Add(parameter);
                command.Parameters[4].Value = entSalida.idMovimiento;
                parameter = new SqlParameter("@idUsuarioCreador", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idUsuarioCreador"
                };
                command.Parameters.Add(parameter);
                command.Parameters[5].Value = entSalida.idUsuarioCreador;
                parameter = new SqlParameter("@idUsuario", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idUsuario"
                };
                command.Parameters.Add(parameter);
                command.Parameters[6].Value = entSalida.idUsuario;
                parameter = new SqlParameter("@NroDocumento", SqlDbType.Decimal)
                {
                    Size = 50,
                    SourceColumn = "NroDocumento"
                };
                command.Parameters.Add(parameter);
                command.Parameters[7].Value = entSalida.numeroDocumento;
                parameter = new SqlParameter("@descripcion", SqlDbType.VarChar)
                {
                    Size = 250,
                    SourceColumn = "descripcion"
                };
                command.Parameters.Add(parameter);
                command.Parameters[8].Value = entSalida.Descripcion;
                parameter = new SqlParameter("@fecha", SqlDbType.VarChar)
                {
                    Size = 250,
                    SourceColumn = "fecha"
                };
                command.Parameters.Add(parameter);
                command.Parameters[9].Value = entSalida.fechaEmision;
                parameter = new SqlParameter("@numSolicitud", SqlDbType.VarChar)
                {
                    Size = 250,
                    SourceColumn = "numSolicitud"
                };
                command.Parameters.Add(parameter);
                command.Parameters[10].Value = entSalida.numSolicitud;
                parameter = new SqlParameter("@tipoSalida", SqlDbType.Int)
                {
                    Size = 250,
                    SourceColumn = "tipoSalida"
                };
                command.Parameters.Add(parameter);
                command.Parameters[11].Value = entSalida.tipoSalida;
                command.ExecuteNonQuery();
                idsalida = Convert.ToInt32(command.Parameters["@idSalida"].Value);
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
        }

        public void EliminarSalida(int idsalida)
        {
            try
            {
                SqlConnection connection = new SqlConnection(cadenaConexion);
                try
                {
                    connection.Open();
                    SqlCommand command1 = new SqlCommand("Bod_EliminarSalidabyId", connection);
                    command1.CommandType = CommandType.StoredProcedure;
                    SqlParameter parameter = new SqlParameter("@idsalida", SqlDbType.Int)
                    {
                        SourceColumn = "idsalida"
                    };
                    command1.Parameters.Add(parameter);
                    command1.Parameters[0].Value = idsalida;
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
            catch (Exception exception2)
            {
                throw exception2;
            }
        }

        public void ObtenSalidaOT(out string numCamion, out string numRampla, out string numCentCosto, string numOt)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            numCamion = "";
            numRampla = "";
            numCentCosto = "";
            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand("tall_obtenNumSalidaOT", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter parameter = new SqlParameter("@numCamion", SqlDbType.VarChar)
                {
                    SourceColumn = "numCamion",
                    Size = 100
                };
                command.Parameters.Add(parameter);
                command.Parameters[0].Direction = ParameterDirection.Output;
                command.Parameters[0].Value = 0;
                parameter = new SqlParameter("@numRampla", SqlDbType.VarChar)
                {
                    SourceColumn = "numRampla",
                    Size = 100
                };
                command.Parameters.Add(parameter);
                command.Parameters[1].Direction = ParameterDirection.Output;
                command.Parameters[1].Value = 0;
                parameter = new SqlParameter("@numCentCosto", SqlDbType.VarChar)
                {
                    SourceColumn = "numCentCosto",
                    Size = 100
                };
                command.Parameters.Add(parameter);
                command.Parameters[2].Direction = ParameterDirection.Output;
                command.Parameters[2].Value = 0;
                parameter = new SqlParameter("@numOt", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "numOt"
                };
                command.Parameters.Add(parameter);
                command.Parameters[3].Value = numOt;
                command.ExecuteNonQuery();
                numCamion = command.Parameters["@numCamion"].Value.ToString();
                numRampla = command.Parameters["@numRampla"].Value.ToString();
                numCentCosto = command.Parameters["@numCentCosto"].Value.ToString();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
        }

        private static bod_Salida ReadEntitySalida(object[] obj)
        {
            bod_Salida salida = new bod_Salida();
            if (obj[0].GetType() != typeof(DBNull))
            {
                salida.idSalida = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                salida.idUsuario = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                salida.idMovimiento = Convert.ToInt32(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                salida.idDocumento = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                salida.numeroDocumento = Convert.ToInt32(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                salida.fechaEmision = obj[5].ToString();
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                salida.Descripcion = obj[6].ToString();
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                salida.idUsuarioCreador = Convert.ToInt32(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                salida.idEstado = Convert.ToInt32(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                salida.idbodega = Convert.ToInt32(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                salida.ingreso = Convert.ToBoolean(obj[10].ToString());
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                salida.numSolicitud = Convert.ToInt32(obj[11].ToString());
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                salida.UsuarioCreador = obj[12].ToString();
            }
            try
            {
                if (obj[13].GetType() != typeof(DBNull))
                {
                    salida.UsuarioRetira = obj[13].ToString();
                }
            }
            catch (Exception)
            {
            }
            return salida;
        }
    }
}

