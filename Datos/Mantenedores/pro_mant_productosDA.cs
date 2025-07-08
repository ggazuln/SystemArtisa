namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class pro_mant_productosDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public pro_mant_productos BucarbyId(int id)
        {
            pro_mant_productos _productos2;
            pro_mant_productos _productos = new pro_mant_productos();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("mant_get_cargabyID", connection);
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
                        _productos2 = _productos;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    _productos = this.ReadEntityProducto(values);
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
            return _productos2;
        }

        public pro_mant_productos BucarbyNombre(string producto)
        {
            pro_mant_productos _productos2;
            pro_mant_productos _productos = new pro_mant_productos();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("mant_get_productoyNombre", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@producto", SqlDbType.VarChar, 200, "producto"));
            command1.Parameters[0].Value = producto;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        _productos2 = _productos;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    _productos = this.ReadEntityProducto(values);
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
            return _productos2;
        }

        public string insertupdateRuta(pro_mant_productos entProducto)
        {
            string str;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Mant_insertupdateProducto", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id", SqlDbType.Int)
                {
                    SourceColumn = "id"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Direction = ParameterDirection.Output;
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entProducto.id;
                parameter = new SqlParameter("@codigo", SqlDbType.VarChar)
                {
                    SourceColumn = "codigo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entProducto.codigo;
                parameter = new SqlParameter("@descripcion", SqlDbType.VarChar)
                {
                    SourceColumn = "descripcion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entProducto.descripcion;
                parameter = new SqlParameter("@estado", SqlDbType.Int)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entProducto.estado;
                parameter = new SqlParameter("@tipo", SqlDbType.Int)
                {
                    SourceColumn = "tipo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entProducto.tipo;
                parameter = new SqlParameter("@id_registro", SqlDbType.Int)
                {
                    SourceColumn = "id_registro"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entProducto.id;
                command2.ExecuteNonQuery();
                str = command2.Parameters["@id"].Value.ToString();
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

        private pro_mant_productos ReadEntityProducto(object[] obj)
        {
            pro_mant_productos _productos = new pro_mant_productos();
            if (obj[0].GetType() != typeof(DBNull))
            {
                _productos.id = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                _productos.codigo = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                _productos.descripcion = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                _productos.tipo = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                _productos.estado = Convert.ToInt32(obj[4].ToString());
            }
            return _productos;
        }
    }
}

