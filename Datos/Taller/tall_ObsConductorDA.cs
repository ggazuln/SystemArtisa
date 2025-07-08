namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class tall_ObsConductorDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public tall_ObsConductor BucarbyId(int id)
        {
            tall_ObsConductor conductor2;
            tall_ObsConductor conductor = new tall_ObsConductor();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Tall_BuscarObservacionConductorbyId", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int, 50, "Id"));
            command1.Parameters[0].Value = id;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        conductor2 = conductor;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    conductor = this.ReadEntityObservacion(values);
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
            return conductor2;
        }

        public void IngresoHHTrabajadas(string hora, string empleado, string idTrabajo)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Tall_IngresoHHTrabajadas", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@hora", SqlDbType.VarChar)
                {
                    SourceColumn = "hora"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = hora;
                parameter = new SqlParameter("@idTrabajo", SqlDbType.VarChar)
                {
                    SourceColumn = "idTrabajo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = idTrabajo;
                parameter = new SqlParameter("@empleado", SqlDbType.VarChar)
                {
                    SourceColumn = "empleado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = empleado;
                command2.ExecuteNonQuery();
            }
            catch (Exception exception)
            {
                throw new Exception("Se ha producido un error en el metodo IngresoHHTrabajadas() ( " + exception.Message + " )", exception);
            }
            finally
            {
                connection.Close();
            }
        }

        private tall_ObsConductor ReadEntityObservacion(object[] obj)
        {
            tall_ObsConductor conductor = new tall_ObsConductor();
            if (obj[0].GetType() != typeof(DBNull))
            {
                conductor.Id = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                conductor.Id_check = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                conductor.Observacion = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                conductor.Id_ot = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                conductor.Estado = Convert.ToBoolean(Convert.ToInt16(obj[4].ToString()));
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                conductor.Motivo_noReparado = Convert.ToInt32(obj[5].ToString());
            }
            return conductor;
        }
    }
}

