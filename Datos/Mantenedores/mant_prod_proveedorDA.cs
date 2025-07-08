namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class mant_prod_proveedorDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public mant_prod_proveedor Buscar(int idproveedor)
        {
            mant_prod_proveedor _proveedor2;
            mant_prod_proveedor _proveedor = new mant_prod_proveedor();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("mant_get_proveedorbyID", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@id", SqlDbType.Int, 50, "id"));
            command1.Parameters[0].Value = idproveedor;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        _proveedor2 = _proveedor;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    _proveedor = this.ReadEntityProveedor(values);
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
            return _proveedor2;
        }

        public string insertupdateProveedor(mant_prod_proveedor entProveedor)
        {
            string message;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Mant_insertupdateProveedor", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idProveedor", SqlDbType.Int)
                {
                    SourceColumn = "idProveedor"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Direction = ParameterDirection.Output;
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entProveedor.idProveedor;
                parameter = new SqlParameter("@rut", SqlDbType.VarChar)
                {
                    SourceColumn = "rut"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entProveedor.rut;
                parameter = new SqlParameter("@razonSocial", SqlDbType.VarChar)
                {
                    SourceColumn = "razonSocial"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entProveedor.razonSocial;
                parameter = new SqlParameter("@condicionPago", SqlDbType.VarChar)
                {
                    SourceColumn = "condicionPago"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entProveedor.condicionPago;
                parameter = new SqlParameter("@contacto", SqlDbType.VarChar)
                {
                    SourceColumn = "contacto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entProveedor.contacto;
                parameter = new SqlParameter("@estado", SqlDbType.Bit)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entProveedor.estado;
                parameter = new SqlParameter("@direccion", SqlDbType.VarChar)
                {
                    SourceColumn = "direccion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entProveedor.direccion;
                parameter = new SqlParameter("@email", SqlDbType.VarChar)
                {
                    SourceColumn = "email"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = entProveedor.email;
                parameter = new SqlParameter("@giro", SqlDbType.VarChar)
                {
                    SourceColumn = "giro"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = entProveedor.giro;
                parameter = new SqlParameter("@telefono", SqlDbType.VarChar)
                {
                    SourceColumn = "telefono"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[9].Value = entProveedor.telefono;
                parameter = new SqlParameter("@idregistro", SqlDbType.VarChar)
                {
                    SourceColumn = "idregistro"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[10].Value = entProveedor.idProveedor;
                command2.ExecuteNonQuery();
                message = command2.Parameters["@idProveedor"].Value.ToString();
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

        private mant_prod_proveedor ReadEntityProveedor(object[] obj)
        {
            mant_prod_proveedor _proveedor = new mant_prod_proveedor();
            if (obj[0].GetType() != typeof(DBNull))
            {
                _proveedor.idProveedor = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                _proveedor.giro = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                _proveedor.razonSocial = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                _proveedor.rut = obj[3].ToString();
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                _proveedor.telefono = obj[4].ToString();
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                _proveedor.condicionPago = obj[5].ToString();
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                _proveedor.contacto = obj[6].ToString();
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                _proveedor.direccion = obj[7].ToString();
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                _proveedor.email = obj[8].ToString();
            }
            return _proveedor;
        }
    }
}

