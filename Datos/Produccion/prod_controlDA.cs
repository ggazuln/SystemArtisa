using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidades;
using System.Data.SqlClient;
using System.Data;
using System.Data.Common;
using System.Configuration;

namespace Datos
{
    public class prod_controlDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;
 
        public void BuscarResumenProduccion(out int cant_fact_noEmit, out int cant_fact_noPag, out int cant_ot_sinRend, out int cant_sol_sinOT, out int cant_rend_sinFact)
        {
            cant_sol_sinOT = 0;
            cant_ot_sinRend = 0;
            cant_fact_noEmit = 0;
            cant_fact_noPag = 0;
            cant_rend_sinFact = 0;

            prod_solicitud entSolicitud = new prod_solicitud();
            SqlConnection cnn;
            cnn = new SqlConnection(cadenaConexion);
            cnn.Open();

            SqlCommand command = new SqlCommand("prod_BuscarResumenProduccion", cnn);
            command.CommandType = CommandType.StoredProcedure;

            DbDataReader reader = (DbDataReader)command.ExecuteReader();
            try
            {


                while (reader.Read())
                {
                    object[] obj = new object[reader.FieldCount];

                    reader.GetValues(obj);
                    cant_sol_sinOT = Convert.ToInt32(obj[0]);
                    cant_ot_sinRend = Convert.ToInt32(obj[1]);
                    cant_rend_sinFact = Convert.ToInt32(obj[2]);
                    cant_fact_noEmit = Convert.ToInt32(obj[3]);
                    cant_fact_noPag = Convert.ToInt32(obj[4]);
                   
                }

            }
            catch (Exception error)
            {
                throw error;
            }

            finally
            {
                cnn.Close();

                reader.Dispose();
            }


        }
    }
}
