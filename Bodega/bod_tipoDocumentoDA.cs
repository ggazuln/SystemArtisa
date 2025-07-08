

namespace Datos
{
    using System;
    using Entidades;
    using System.Data.SqlClient;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Collections.Generic;
    public class bod_tipoDocumentoDA
    {

        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        bod_tipoDocumento entTipoDoc;
        public bod_tipoDocumento BuscarbyID(int idtipoDoc)
        {
            entTipoDoc = new bod_tipoDocumento();
            SqlConnection cnn;

            cnn = new SqlConnection(cadenaConexion);
            //
            cnn.Open();
            SqlCommand command = new SqlCommand("Bod_BuscarbyIdtipoDoc", cnn);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(new SqlParameter("@idtipoDoc", SqlDbType.Int, 50, "idtipoDoc"));
            command.Parameters[0].Value = idtipoDoc;
            DbDataReader reader = (DbDataReader)command.ExecuteReader();

            try
            {
                // check if reader hase any value then return true otherwise return false
                while (reader.Read())
                {

                    object[] obj = new object[reader.FieldCount];

                    reader.GetValues(obj);

                    entTipoDoc = ReadEntityTipoDoc(obj);
                }
                reader.Close();

                return entTipoDoc;

            }
            catch (Exception error)
            {
                //cnn.Close();

                 throw error;

            }
            finally
            {
                cnn.Close();

                //reader.Dispose();

            }
        }

        private bod_tipoDocumento ReadEntityTipoDoc(object[] obj)
        {
            entTipoDoc = new bod_tipoDocumento();
            //
            if (obj[0].GetType() != typeof(System.DBNull))
            {
                entTipoDoc.IdTipoDocumento = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(System.DBNull))
            {
                entTipoDoc.Descripcion = obj[1].ToString() ;
            }
            return entTipoDoc;
        }
    }  
 
}
