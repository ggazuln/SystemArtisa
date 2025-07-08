namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class usuarioDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public static void ActualizarDatosUsuario(usuario user2)
        {
            using (SqlConnection connection = new SqlConnection(cadenaConexion))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    SqlCommand command = new SqlCommand("ActualizarDatosUsuario", connection, transaction);
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@idUsuario", user2.Id);
                    command.Parameters.AddWithValue("@pass", user2.Password);

                    command.ExecuteNonQuery();
                    transaction.Commit();
                }
                catch (Exception exception)
                {
                    transaction.Rollback();
                    throw exception;
                }
            }
        }

        public static void Auditoria(string Id, string valorOld, string valor, string idProducto, int idSalida)
        {
            using (SqlConnection connection = new SqlConnection(cadenaConexion))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("Auditoria", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@idUsuario", Id);
                        command.Parameters.AddWithValue("@valor_anterior", valorOld);
                        command.Parameters.AddWithValue("@nuevo_Valor", valor);
                        command.Parameters.AddWithValue("@idproducto", idProducto);
                        command.Parameters.AddWithValue("@idSalida", idSalida);

                        command.ExecuteNonQuery();
                    }
                }
                catch (Exception exception)
                {
                    throw exception;
                }
            }
        }

        public static usuario BuscarbyUsuario(string user)
        {
            usuario result = new usuario();

            using (SqlConnection connection = new SqlConnection(cadenaConexion))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("buscar_usuariobyName", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@user", user);

                    using (DbDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            object[] values = new object[reader.FieldCount];
                            reader.GetValues(values);
                            result = ReadEntityUsuario(values);
                        }
                    }
                }
            }

            return result;
        }


        public static usuario BuscarbyUsuarioId(string userId)
        {
            usuario result = new usuario();

            using (SqlConnection connection = new SqlConnection(cadenaConexion))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("BuscarbyUsuarioId", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@IDUSUARIO", userId);

                    using (DbDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            object[] values = new object[reader.FieldCount];
                            reader.GetValues(values);
                            result = ReadEntityUsuario(values);
                        }
                    }
                }
            }

            return result;
        }

        public static usuario BuscarEmpresa(string empresaName)
        {
            usuario result = new usuario();

            using (SqlConnection connection = new SqlConnection(cadenaConexion))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("buscar_empresaByName", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@empresaName", empresaName);

                    using (DbDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            object[] values = new object[reader.FieldCount];
                            reader.GetValues(values);
                            result = ReadEntityEmpresa(values);
                        }
                    }
                }
            }

            return result;
        }
        public static string DifHora()
        {
            string result = "";

            //using (SqlConnection connection = new SqlConnection(cadenaConexion))
            //{
            //    connection.Open();
            //    using (SqlCommand command = new SqlCommand("Tall_GetDifHoraServer", connection))
            //    {
            //        command.CommandType = CommandType.StoredProcedure;

            //        using (DbDataReader reader = command.ExecuteReader())
            //        {
            //            if (reader.Read())
            //            {
            //                object[] values = new object[reader.FieldCount];
            //                reader.GetValues(values);
            //                result = values[0].ToString();
            //            }
            //        }
            //    }
            //}

            return "0";
        }

        public void InsertUpdate(usuario entUsuario)
        {
            using (SqlConnection connection = new SqlConnection(cadenaConexion))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();
                try
                {
                    SqlCommand command = new SqlCommand("InsertUpdateUsuario", connection, transaction);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add("@idUsuario", SqlDbType.Int).Value = entUsuario.Id;
                    command.Parameters.Add("@Nombre", SqlDbType.VarChar, 50).Value = entUsuario.Nombre;
                    command.Parameters.Add("@Apellido", SqlDbType.VarChar, 50).Value = entUsuario.Apellido;
                    command.Parameters.Add("@Mail", SqlDbType.VarChar, 50).Value = entUsuario.Mail;
                    command.Parameters.Add("@Usuario", SqlDbType.VarChar, 50).Value = entUsuario.Usuario;
                    command.Parameters.Add("@rol", SqlDbType.VarChar, 50).Value = entUsuario.Rol;
                    command.Parameters.Add("@Idbodega", SqlDbType.VarChar, 50).Value = entUsuario.Idbodega;
                    command.Parameters.Add("@Bodegas", SqlDbType.VarChar, 50).Value = entUsuario.Bodegas ?? "0";
                    command.ExecuteNonQuery();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new Exception("Se ha producido un error en el metodo InsertUpdate ( " + ex.Message + " )", ex);
                }
            }
        }


        private static usuario ReadEntityEmpresa(object[] obj)
        {
            usuario usuario = new usuario();
            usuario.Empresa = GetStringOrNull(obj[0]);
            usuario.rut = GetStringOrNull(obj[1]);
            usuario.direccionEmpresa = GetStringOrNull(obj[2]);
            usuario.telefono = GetStringOrNull(obj[3]);
            usuario.giro = GetStringOrNull(obj[4]);
            usuario.logo = GetStringOrNull(obj[5]);
            usuario.ciudad = GetStringOrNull(obj[6]);
            usuario.Mail = GetStringOrNull(obj[7]);
            return usuario;
        }

        private static string GetStringOrNull(object value)
        {
            return value.GetType() != typeof(DBNull) ? value.ToString() : null;
        }

        private static usuario ReadEntityUsuario(object[] obj)
        {
            usuario usuario = new usuario();
            usuario.Id = obj[0] != DBNull.Value ? Convert.ToInt32(obj[0]) : 0;
            usuario.Usuario = GetStringOrNull(obj[1]);
            usuario.Apellido = GetStringOrNull(obj[2]);
            usuario.Bodegas = GetStringOrNull(obj[3]);
            usuario.Idbodega = obj[4] != DBNull.Value ? Convert.ToInt32(obj[4]) : 0;
            usuario.Mail = GetStringOrNull(obj[5]);
            usuario.Nombre = GetStringOrNull(obj[6]);
            usuario.Password = GetStringOrNull(obj[7]);
            usuario.Rol = GetStringOrNull(obj[8]);
            usuario.Fecha = obj[9] != DBNull.Value ? Convert.ToDateTime(obj[9]) : DateTime.MinValue;
            usuario.rut = GetStringOrNull(obj[10]);
            usuario.cargo = GetStringOrNull(obj[11]);
            return usuario;
        }
        public static usuario Ticket2Usuario(string r)
        {
            usuario usuario = new usuario();
            char[] separator = new char[] { '|' };
            string[] strArray = r.Split(separator);
            usuario.Id = Convert.ToInt32(strArray[0]);
            usuario.Usuario = GetStringOrNull(strArray[1]);
            usuario.Nombre = GetStringOrNull(strArray[2]);
            usuario.Apellido = GetStringOrNull(strArray[3]);
            usuario.Rol = GetStringOrNull(strArray[4]);
            usuario.Idbodega = Convert.ToInt32(strArray[5]);
            usuario.Password = GetStringOrNull(strArray[6]);
            usuario.Mail = GetStringOrNull(strArray[7]);
            usuario.Fecha = Convert.ToDateTime(strArray[8]);
            usuario.rut = GetStringOrNull(strArray[10]);
            usuario.cargo = GetStringOrNull(strArray[11]);
            return usuario;
        }
    }
}

