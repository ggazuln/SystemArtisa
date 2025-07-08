namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class mant_prod_personalDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public mant_prod_personal BucarbyId(int id)
        {
            mant_prod_personal _personal2;
            mant_prod_personal _personal = new mant_prod_personal();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("mant_get_PersonalbyID", connection);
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
                        _personal2 = _personal;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    _personal = this.ReadEntityPersonal(values);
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
            return _personal2;
        }

        public mant_prod_personal BucaryNombre(string nombre)
        {
            mant_prod_personal _personal2;
            mant_prod_personal _personal = new mant_prod_personal();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("mant_get_PersonalbyNombre", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@nombre", SqlDbType.VarChar, 200, "nombre"));
            command1.Parameters[0].Value = nombre;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        _personal2 = _personal;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    _personal = this.ReadEntityPersonal(values);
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
            return _personal2;
        }

        public string insertupdatePersonal(mant_prod_personal entPersonal)
        {
            string message;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Mant_insertupdatePersonal", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id", SqlDbType.Int)
                {
                    SourceColumn = "id"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Direction = ParameterDirection.Output;
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entPersonal.id;
                parameter = new SqlParameter("@rut", SqlDbType.VarChar)
                {
                    SourceColumn = "rut"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entPersonal.rut;
                parameter = new SqlParameter("@nombre", SqlDbType.VarChar)
                {
                    SourceColumn = "nombre"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entPersonal.nombre;
                parameter = new SqlParameter("@tipo", SqlDbType.VarChar)
                {
                    SourceColumn = "tipo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entPersonal.tipo;
                parameter = new SqlParameter("@idbodega", SqlDbType.Int)
                {
                    SourceColumn = "idbodega"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entPersonal.idBodega;
                parameter = new SqlParameter("@estado", SqlDbType.Bit)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entPersonal.estado;
                parameter = new SqlParameter("@venLicCond", SqlDbType.DateTime)
                {
                    SourceColumn = "venLicCond"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entPersonal.venLicCond;
                parameter = new SqlParameter("@celular", SqlDbType.VarChar)
                {
                    SourceColumn = "celular"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = entPersonal.celular;
                parameter = new SqlParameter("@direccion", SqlDbType.VarChar)
                {
                    SourceColumn = "direccion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = entPersonal.direccion;
                parameter = new SqlParameter("@contacto", SqlDbType.VarChar)
                {
                    SourceColumn = "contacto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[9].Value = entPersonal.contacto;
                parameter = new SqlParameter("@mailContacto", SqlDbType.VarChar)
                {
                    SourceColumn = "mailContacto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[10].Value = entPersonal.mailContacto;
                parameter = new SqlParameter("@fonoContacto", SqlDbType.VarChar)
                {
                    SourceColumn = "fonoContacto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[11].Value = entPersonal.fonoContacto;
                parameter = new SqlParameter("@idregistro", SqlDbType.VarChar)
                {
                    SourceColumn = "idregistro"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[12].Value = entPersonal.id;
                parameter = new SqlParameter("@banco", SqlDbType.VarChar)
                {
                    SourceColumn = "banco"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[13].Value = entPersonal.banco;
                parameter = new SqlParameter("@cuenta", SqlDbType.VarChar)
                {
                    SourceColumn = "cuenta"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[14].Value = entPersonal.cuenta;
                parameter = new SqlParameter("@tipoCuenta", SqlDbType.VarChar)
                {
                    SourceColumn = "tipoCuenta"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[15].Value = entPersonal.tipoCuenta;
                parameter = new SqlParameter("@ven_ci", SqlDbType.DateTime)
                {
                    SourceColumn = "ven_ci"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x10].Value = entPersonal.venCI;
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

        private mant_prod_personal ReadEntityPersonal(object[] obj)
        {
            mant_prod_personal _personal = new mant_prod_personal();
            if (obj[0].GetType() != typeof(DBNull))
            {
                _personal.id = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                _personal.rut = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                _personal.nombre = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                _personal.tipo = obj[3].ToString();
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                _personal.idBodega = obj[4].ToString();
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                _personal.estado = obj[5].ToString() == "Activo";
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                _personal.venLicCond = Convert.ToDateTime(obj[6]).Date;
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                _personal.celular = obj[7].ToString();
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                _personal.direccion = obj[8].ToString();
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                _personal.contacto = obj[9].ToString();
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                _personal.mailContacto = obj[10].ToString();
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                _personal.fonoContacto = obj[11].ToString();
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                _personal.banco = obj[12].ToString();
            }
            if (obj[13].GetType() != typeof(DBNull))
            {
                _personal.cuenta = obj[13].ToString();
            }
            if (obj[14].GetType() != typeof(DBNull))
            {
                _personal.tipoCuenta = obj[14].ToString();
            }
            if (obj[15].GetType() != typeof(DBNull))
            {
                _personal.venCI = Convert.ToDateTime(obj[15]).Date;
            }
            return _personal;
        }

        public bool ValidaNombre(string nombre)
        {
            bool flag;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            try
            {
                SqlCommand command1 = new SqlCommand("mant_valida_PersonalbyNombre", connection);
                command1.CommandType = CommandType.StoredProcedure;
                command1.Parameters.Add(new SqlParameter("@nombre", SqlDbType.VarChar, 250, "nombre"));
                command1.Parameters[0].Value = nombre;
                command1.Parameters.Add(new SqlParameter("@retorno", SqlDbType.Bit, 1, "retorno"));
                command1.Parameters[1].Direction = ParameterDirection.Output;
                command1.Parameters[1].Value = 0;
                command1.ExecuteNonQuery();
                flag = Convert.ToBoolean(command1.Parameters["@retorno"].Value.ToString());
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
    }
}

