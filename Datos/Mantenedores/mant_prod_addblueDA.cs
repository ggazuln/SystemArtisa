namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.SqlClient;

    public class mant_prod_addblueDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public string delete(mant_prod_addblue entAddBlue)
        {
            string message;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            try
            {
                SqlCommand command1 = new SqlCommand("prod_deleteAddBlue", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idViaje", SqlDbType.Int)
                {
                    SourceColumn = "idViaje"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entAddBlue.idViaje;
                parameter = new SqlParameter("@idAddBlue", SqlDbType.Int)
                {
                    SourceColumn = "idAddBlue"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entAddBlue.idAddBlue;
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

        public string insertupdate(mant_prod_addblue entAddBlue)
        {
            string str;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            try
            {
                SqlCommand command1 = new SqlCommand("prod_insertAddBlue", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id_orden_trabajo", SqlDbType.Int)
                {
                    SourceColumn = "id_orden_trabajo"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entAddBlue.idViaje;
                parameter = new SqlParameter("@idViaje", SqlDbType.Int)
                {
                    SourceColumn = "idViaje"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entAddBlue.idAddBlue;
                parameter = new SqlParameter("@ciudad", SqlDbType.VarChar, 70)
                {
                    SourceColumn = "ciudad"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entAddBlue.Ciudad;
                parameter = new SqlParameter("@fecha", SqlDbType.DateTime)
                {
                    SourceColumn = "fecha"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entAddBlue.Fecha;
                parameter = new SqlParameter("@nroGuia", SqlDbType.VarChar, 0x19)
                {
                    SourceColumn = "nroGuia"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entAddBlue.NroGuia;
                parameter = new SqlParameter("@litros", SqlDbType.Float)
                {
                    SourceColumn = "litros"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entAddBlue.Litros;
                parameter = new SqlParameter("@valorXLitro", SqlDbType.Float)
                {
                    SourceColumn = "valorXLitro"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entAddBlue.ValorXLitro;
                parameter = new SqlParameter("@kms", SqlDbType.Float)
                {
                    SourceColumn = "kms"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = entAddBlue.KMS;
                parameter = new SqlParameter("@rendimiento", SqlDbType.Float)
                {
                    SourceColumn = "rendimiento"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = entAddBlue.Rendimiento;
                parameter = new SqlParameter("@kmsini", SqlDbType.Float)
                {
                    SourceColumn = "kmsini"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[9].Value = entAddBlue.KMSINI;
                command2.ExecuteNonQuery();
                str = "0";
            }
            catch (Exception)
            {
                str = "Datos no Correctos";
            }
            finally
            {
                connection.Close();
            }
            return str;
        }
    }
}

