namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class mant_prod_rutasDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public void asignaRutaCliente(mant_prod_rutas entRuta)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Mant_insertupdateRutaCliente", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idRuta", SqlDbType.Int)
                {
                    SourceColumn = "idRuta"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entRuta.id;
                parameter = new SqlParameter("@idCliente", SqlDbType.Int)
                {
                    SourceColumn = "idCliente"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entRuta.idCliente;
                parameter = new SqlParameter("@CostosCarga", SqlDbType.Decimal)
                {
                    SourceColumn = "CostosCarga"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entRuta.CostosCarga;
                parameter = new SqlParameter("@CostosViaje", SqlDbType.Decimal)
                {
                    SourceColumn = "CostosViaje"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entRuta.CostosViaje;
                parameter = new SqlParameter("@CostosMinimo", SqlDbType.Decimal)
                {
                    SourceColumn = "CostosMinimo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entRuta.CostosMinimo;
                parameter = new SqlParameter("@idusuario", SqlDbType.Int)
                {
                    SourceColumn = "idusuario"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entRuta.idUsuario;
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

        public mant_prod_rutas BucarbyId(int id)
        {
            mant_prod_rutas _rutas2;
            mant_prod_rutas _rutas = new mant_prod_rutas();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("mant_get_rutabyID", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@id", SqlDbType.Int, 50, "id"));
            command1.Parameters[0].Value = id;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        _rutas2 = _rutas;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    _rutas = this.ReadEntityRutas(values);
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
            return _rutas2;
        }

        public mant_prod_rutas BucarbyNombre(string ruta)
        {
            mant_prod_rutas _rutas2;
            mant_prod_rutas _rutas = new mant_prod_rutas();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("mant_get_rutabyNombre", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@ruta", SqlDbType.VarChar, 200, "ruta"));
            command1.Parameters[0].Value = ruta;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        _rutas2 = _rutas;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    _rutas = this.ReadEntityRutas(values);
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
            return _rutas2;
        }

        public string insertupdateRuta(mant_prod_rutas entRuta)
        {
            string message;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Mant_insertupdateRuta", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id", SqlDbType.Int)
                {
                    SourceColumn = "id"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Direction = ParameterDirection.Output;
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entRuta.id;
                parameter = new SqlParameter("@codigo", SqlDbType.VarChar)
                {
                    SourceColumn = "codigo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entRuta.codigo;
                parameter = new SqlParameter("@descripcion", SqlDbType.VarChar)
                {
                    SourceColumn = "descripcion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entRuta.descripcion;
                parameter = new SqlParameter("@estado", SqlDbType.Bit)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entRuta.estado;
                parameter = new SqlParameter("@kilometrajeEstimado", SqlDbType.Int)
                {
                    SourceColumn = "kilometrajeEstimado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entRuta.kilometrajeEstimado;
                parameter = new SqlParameter("@id_registro", SqlDbType.Int)
                {
                    SourceColumn = "id_registro"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entRuta.id;
                parameter = new SqlParameter("@desde", SqlDbType.VarChar)
                {
                    SourceColumn = "desde"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entRuta.desde;
                parameter = new SqlParameter("@hasta", SqlDbType.VarChar)
                {
                    SourceColumn = "hasta"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = entRuta.hasta;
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

        public string insertupdateRutaCliente(int idcliente, string ruta)
        {
            string message;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Mant_insertupdateRutaCliente", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idcliente", SqlDbType.Int)
                {
                    SourceColumn = "idcliente"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = idcliente;
                parameter = new SqlParameter("@ruta", SqlDbType.VarChar)
                {
                    SourceColumn = "ruta"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = ruta;
                command2.ExecuteNonQuery();
                message = "0";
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

        private mant_prod_rutas ReadEntityRutas(object[] obj)
        {
            mant_prod_rutas _rutas = new mant_prod_rutas();
            if (obj[0].GetType() != typeof(DBNull))
            {
                _rutas.id = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                _rutas.codigo = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                _rutas.descripcion = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                _rutas.estado = Convert.ToBoolean(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                _rutas.kilometrajeEstimado = Convert.ToInt32(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                _rutas.desde = obj[5].ToString();
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                _rutas.hasta = obj[6].ToString();
            }
            return _rutas;
        }
    }
}

