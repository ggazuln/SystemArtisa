namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class prod_clientesDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public prod_clientes BucarbyId(int id)
        {
            prod_clientes _clientes2;
            prod_clientes _clientes = new prod_clientes();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("mant_get_clientesbyID", connection);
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
                        _clientes2 = _clientes;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    _clientes = this.ReadEntityClientes(values);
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
            return _clientes2;
        }

        public prod_clientes Bucarbynombre(string cliente)
        {
            prod_clientes _clientes2;
            prod_clientes _clientes = new prod_clientes();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("mant_get_clientesbyNombre", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@cliente", SqlDbType.VarChar, 200, "cliente"));
            command1.Parameters[0].Value = cliente;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        _clientes2 = _clientes;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    _clientes = this.ReadEntityClientes(values);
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
            return _clientes2;
        }

        public string insertupdateCliente(prod_clientes entCliente)
        {
            string str;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Mant_insertupdateCliente", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id", SqlDbType.Int)
                {
                    SourceColumn = "id"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Direction = ParameterDirection.Output;
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entCliente.id;
                parameter = new SqlParameter("@razonSocial", SqlDbType.VarChar)
                {
                    SourceColumn = "razonSocial"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entCliente.razonSocial;
                parameter = new SqlParameter("@rut", SqlDbType.VarChar)
                {
                    SourceColumn = "rut"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entCliente.rut;
                parameter = new SqlParameter("@giro", SqlDbType.VarChar)
                {
                    SourceColumn = "giro"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entCliente.giro;
                parameter = new SqlParameter("@direccion", SqlDbType.VarChar)
                {
                    SourceColumn = "direccion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entCliente.direccion;
                parameter = new SqlParameter("@region", SqlDbType.Int)
                {
                    SourceColumn = "region"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entCliente.region;
                parameter = new SqlParameter("@ciudad", SqlDbType.Int)
                {
                    SourceColumn = "ciudad"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entCliente.ciudad;
                parameter = new SqlParameter("@comuna", SqlDbType.Int)
                {
                    SourceColumn = "comuna"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = entCliente.comuna;
                parameter = new SqlParameter("@fono", SqlDbType.VarChar)
                {
                    SourceColumn = "fono"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = entCliente.celular;
                parameter = new SqlParameter("@celular", SqlDbType.VarChar)
                {
                    SourceColumn = "celular"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[9].Value = entCliente.celular;
                parameter = new SqlParameter("@mailContacto", SqlDbType.VarChar)
                {
                    SourceColumn = "mailContacto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[10].Value = entCliente.mailContacto;
                parameter = new SqlParameter("@estado", SqlDbType.Int)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[11].Value = entCliente.estado;
                parameter = new SqlParameter("@id_cuentaContable", SqlDbType.Int)
                {
                    SourceColumn = "id_cuentaContable"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[12].Value = entCliente.id_cuentaContable;
                parameter = new SqlParameter("@contacto", SqlDbType.VarChar)
                {
                    SourceColumn = "contacto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[13].Value = entCliente.contacto;
                parameter = new SqlParameter("@idregistro", SqlDbType.VarChar)
                {
                    SourceColumn = "idregistro"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[14].Value = entCliente.id;
                parameter = new SqlParameter("@condicion_pago", SqlDbType.VarChar)
                {
                    SourceColumn = "condicion_pago"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[15].Value = entCliente.condicion_pago;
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

        private prod_clientes ReadEntityClientes(object[] obj)
        {
            prod_clientes _clientes = new prod_clientes();
            if (obj[0].GetType() != typeof(DBNull))
            {
                _clientes.id = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                _clientes.rut = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                _clientes.razonSocial = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                _clientes.giro = obj[3].ToString();
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                _clientes.direccion = obj[4].ToString();
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                _clientes.contacto = obj[5].ToString();
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                _clientes.fono = obj[6].ToString();
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                _clientes.celular = obj[7].ToString();
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                _clientes.mailContacto = obj[8].ToString();
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                _clientes.id_cuentaContable = Convert.ToInt32(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                _clientes.estado = Convert.ToInt32(obj[10].ToString());
            }
            return _clientes;
        }
    }
}

