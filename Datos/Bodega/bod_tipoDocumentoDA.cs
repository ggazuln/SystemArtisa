namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class bod_tipoDocumentoDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;
        private bod_tipoDocumento entTipoDoc;

        public bod_tipoDocumento BuscarbyID(int idtipoDoc)
        {
            bod_tipoDocumento entTipoDoc;
            this.entTipoDoc = new bod_tipoDocumento();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_BuscarbyIdtipoDoc", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@idtipoDoc", SqlDbType.Int, 50, "idtipoDoc"));
            command1.Parameters[0].Value = idtipoDoc;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        reader.Close();
                        entTipoDoc = this.entTipoDoc;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    this.entTipoDoc = this.ReadEntityTipoDoc(values);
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
            return entTipoDoc;
        }

        private bod_tipoDocumento ReadEntityTipoDoc(object[] obj)
        {
            this.entTipoDoc = new bod_tipoDocumento();
            if (obj[0].GetType() != typeof(DBNull))
            {
                this.entTipoDoc.IdTipoDocumento = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                this.entTipoDoc.Descripcion = obj[1].ToString();
            }
            return this.entTipoDoc;
        }
    }
}

