using Entidades.Mantenedores;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos.Mantenedores
{
    public class mant_prod_rendicionesDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;
        mant_prod_rendiciones ent;
        public string insertupdate(mant_prod_rendiciones entRendiciones)
        {
            string id = "";
            SqlConnection cnn = new SqlConnection(cadenaConexion);
            cnn.Open();
            try
            {
                SqlCommand command = new SqlCommand("mant_insertrendiciones", cnn);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter param;

                param = new SqlParameter("@id", SqlDbType.Int);
                param.SourceColumn = "id";
                command.Parameters.Add(param);
                command.Parameters[0].Value = entRendiciones.id;

                param = new SqlParameter("@idViaje", SqlDbType.VarChar, 10);
                param.SourceColumn = "idViaje";
                command.Parameters.Add(param);
                command.Parameters[1].Value = entRendiciones.codigo;

                param = new SqlParameter("@ciudad", SqlDbType.VarChar, 200);
                param.SourceColumn = "ciudad";
                command.Parameters.Add(param);
                command.Parameters[2].Value = entRendiciones.descripcion;

                param = new SqlParameter("@fecha", SqlDbType.Bit);
                param.SourceColumn = "fecha";
                command.Parameters.Add(param);
                command.Parameters[3].Value = entRendiciones.estado;
                

                command.ExecuteNonQuery();
                //id = command.Parameters["@id"].Value.ToString();

                return "0";
            }
            catch (Exception error)
            {
                id = error.Message;
                return id;

            }
            finally
            {
                cnn.Close();

            }

        }


        public string delete(mant_prod_rendiciones entRendiciones)
        {
            string id = "";
            SqlConnection cnn = new SqlConnection(cadenaConexion);
            cnn.Open();
            try
            {
                SqlCommand command = new SqlCommand("mant_deleterendiciones", cnn);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter param;

                param = new SqlParameter("@id", SqlDbType.Int);
                param.SourceColumn = "id";
                command.Parameters.Add(param);
                command.Parameters[0].Value = entRendiciones.id;


                command.ExecuteNonQuery();
                //id = command.Parameters["@id"].Value.ToString();

                return "0";
            }
            catch (Exception error)
            {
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
