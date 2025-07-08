using Entidades;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Datos
{
    public class prod_tipo_gastoDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public string insertupdateGastoOT(prod_tipo_gasto entGasto)
        {

            string id = "";
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Prod_insertupdateGastoOT", cnn);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter param;


                param = new SqlParameter("@id", SqlDbType.Int);
                param.SourceColumn = "id";
                command.Parameters.Add(param);
                command.Parameters[0].Value = entGasto.id_gasto;
 

                param = new SqlParameter("@cantidad", SqlDbType.Decimal);
                param.SourceColumn = "cantidad";
                command.Parameters.Add(param);
                command.Parameters[1].Value = entGasto.cantidad;

                param = new SqlParameter("@gasto", SqlDbType.Decimal);
                param.SourceColumn = "gasto";
                command.Parameters.Add(param);
                command.Parameters[2].Value = entGasto.gasto;
                param = new SqlParameter("@detalle", SqlDbType.VarChar);
                param.SourceColumn = "detalle";
                command.Parameters.Add(param);
                command.Parameters[3].Value = entGasto.detalle;
                 

                param = new SqlParameter("@id_ordenTrabajo", SqlDbType.Int);
                param.SourceColumn = "id_ordenTrabajo";
                command.Parameters.Add(param);
                command.Parameters[4].Value = entGasto.id_orden_trabajo;
                command.ExecuteNonQuery();

                id = command.Parameters["@id"].Value.ToString();
                return id;
            }
            catch (Exception error)
            {
                //cnn.Close();
                id = error.Message;
                return id;
            }
            finally
            {
                cnn.Close();
                 
            }
              
        }



    }
}
