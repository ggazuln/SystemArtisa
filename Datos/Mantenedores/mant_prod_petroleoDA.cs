namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.SqlClient;

    public class mant_prod_petroleoDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public string delete(mant_prod_petroleo entPetroleo)
        {
            string str;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            try
            {
                SqlCommand command1 = new SqlCommand("prod_deletePetroleo", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idViaje", SqlDbType.Int)
                {
                    SourceColumn = "idViaje"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entPetroleo.idViaje;
                parameter = new SqlParameter("@idPetroleo", SqlDbType.Int)
                {
                    SourceColumn = "idPetroleo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entPetroleo.idPetroleo;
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

        public string insertupdate(mant_prod_petroleo entPetroleo)
        {
            string str;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            try
            {
                SqlCommand command1 = new SqlCommand("prod_insertPetroleo", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id_orden_trabajo", SqlDbType.Int)
                {
                    SourceColumn = "id_orden_trabajo"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entPetroleo.idViaje;
                parameter = new SqlParameter("@idViaje", SqlDbType.Int)
                {
                    SourceColumn = "idViaje"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entPetroleo.idPetroleo;
                parameter = new SqlParameter("@ciudad", SqlDbType.VarChar, 70)
                {
                    SourceColumn = "ciudad"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entPetroleo.Ciudad;
                parameter = new SqlParameter("@fecha", SqlDbType.DateTime)
                {
                    SourceColumn = "fecha"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entPetroleo.Fecha;
                parameter = new SqlParameter("@nroGuia", SqlDbType.VarChar, 0x19)
                {
                    SourceColumn = "nroGuia"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entPetroleo.NroGuia;
                parameter = new SqlParameter("@litros", SqlDbType.Float)
                {
                    SourceColumn = "litros"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entPetroleo.Litros;
                parameter = new SqlParameter("@valorXLitro", SqlDbType.Float)
                {
                    SourceColumn = "valorXLitro"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entPetroleo.ValorXLitro;
                parameter = new SqlParameter("@kms", SqlDbType.Float)
                {
                    SourceColumn = "kms"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = entPetroleo.KMS;
                parameter = new SqlParameter("@rendimiento", SqlDbType.Float)
                {
                    SourceColumn = "rendimiento"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = entPetroleo.Rendimiento;
                parameter = new SqlParameter("@kmsini", SqlDbType.Float)
                {
                    SourceColumn = "kmsini"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[9].Value = entPetroleo.KMSINI;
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

