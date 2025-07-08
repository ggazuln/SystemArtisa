

namespace Datos
{
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;
    using Entidades;
    public class bod_ServiciosDA
    {

        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;



        public bod_Servicios Buscar(int idServicios)
        {
            bod_Servicios entServicios = new bod_Servicios();
            SqlConnection cnn;
            cnn = new SqlConnection(cadenaConexion);
            cnn.Open();
            SqlCommand command = new SqlCommand("Bod_BuscarServicios", cnn);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(new SqlParameter("@idServicios", SqlDbType.Int, 50, "idServicios"));
            command.Parameters[0].Value = idServicios;
            DbDataReader reader = (DbDataReader)command.ExecuteReader();
            try
            {
                // check if reader hase any value then return true otherwise return false
                while (reader.Read())
                {
                    object[] obj = new object[reader.FieldCount];
                    reader.GetValues(obj);
                    entServicios = ReadEntityServicios(obj);
                    
                } return entServicios;


            }
            catch (Exception error)
            {
                //cnn.Close();
                 throw error;

            }
            finally
            {
                cnn.Close();

                reader.Dispose();
            }




        }

        public int ServicioYaIngresado(int idOc)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("bod_ValidaExisteServicio", cnn);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter param;

                param = new SqlParameter("@idDetalle", SqlDbType.Int);
                param.SourceColumn = "idDetalle";
                command.Parameters.Add(param);
                command.Parameters[0].Value = idOc;

                return (Convert.ToInt32(command.ExecuteScalar()));

            }
            catch (Exception error)
            {

                //cnn.Close();
                throw error;
            }
            finally
            {
                cnn.Close();

            }

        }
   

    public void CreaServicios(out int idServicios, bod_Servicios Servicios)
        {
            idServicios = 0;
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_InsUpdateServicios", cnn);
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter param;
                param = new SqlParameter("@idServicios", SqlDbType.Int);
                param.SourceColumn = "idServicios";
                command.Parameters.Add(param);
                command.Parameters[0].Direction = ParameterDirection.Output;
                command.Parameters[0].Value = 0;

                param = new SqlParameter("@idBodega", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idBodega";
                command.Parameters.Add(param);
                command.Parameters[1].Value = Servicios.idbodega;

                param = new SqlParameter("@idEstado", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idEstado";
                command.Parameters.Add(param);
                command.Parameters[2].Value = Servicios.idEstado;

                param = new SqlParameter("@idOrdenCompra", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idOrdenCompra";
                command.Parameters.Add(param);
                command.Parameters[3].Value = Servicios.idOrdenCompra;

                param = new SqlParameter("@Descripcion", SqlDbType.VarChar);
                param.Size = 50;
                param.SourceColumn = "Descripcion";
                command.Parameters.Add(param);
                command.Parameters[4].Value = Servicios.Descripcion;

                param = new SqlParameter("@fechaEmision", SqlDbType.DateTime);
                param.Size = 50;
                param.SourceColumn = "fechaEmision";
                command.Parameters.Add(param);
                command.Parameters[5].Value = Servicios.fechaEmision;

                param = new SqlParameter("@idDetalleOC", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idDetalleOC";
                command.Parameters.Add(param);
                command.Parameters[6].Value = Servicios.idDetalleOC;

                param = new SqlParameter("@id_centroCosto", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "id_centroCosto";
                command.Parameters.Add(param);
                command.Parameters[7].Value = Servicios.id_centroCosto;
                param = new SqlParameter("@UsuarioCreador", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "UsuarioCreador";
                command.Parameters.Add(param);
                command.Parameters[8].Value = Servicios.UsuarioCreador;
                param = new SqlParameter("@id", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "id";
                command.Parameters.Add(param);
                command.Parameters[9].Value = Servicios.idServicio;

                param = new SqlParameter("@NroDocumento", SqlDbType.VarChar);
                param.Size = 50;
                param.SourceColumn = "NroDocumento";
                command.Parameters.Add(param);
                command.Parameters[10].Value = Servicios.NroDocumento;

                command.ExecuteNonQuery();
                idServicios = Convert.ToInt32(command.Parameters["@idServicios"].Value);
            }
            catch (Exception error)
            {

                 throw error;
            }
            finally
            {
                cnn.Close();
            }


        }

        public int BuscarbyOC(int idOc)
        {
            {
                SqlConnection cnn = new SqlConnection(cadenaConexion);

                try
                {

                    cnn.Open();
                    SqlCommand command = new SqlCommand("Bod_BuscarbyOC", cnn);
                    command.CommandType = CommandType.StoredProcedure;

                    SqlParameter param;

                    param = new SqlParameter("@idOC", SqlDbType.Int);
                    param.SourceColumn = "idOC";
                    command.Parameters.Add(param);
                    command.Parameters[0].Value = idOc;

                    return (Convert.ToInt32(command.ExecuteScalar()));

                }
                catch (Exception error)
                {

                    //cnn.Close();
                     throw error;
                }
                finally
                {
                    cnn.Close();

                }

            }
        }
        private static bod_Servicios ReadEntityServicios(object[] obj)
        {

            bod_Servicios entServicios = new bod_Servicios();

            if (obj[0].GetType() != typeof(System.DBNull))
            {
                entServicios.idServicio = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(System.DBNull))
            {
                entServicios.Descripcion = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(System.DBNull))
            {
                entServicios.fechaEmision = Convert.ToDateTime(obj[2].ToString());
            }

            if (obj[3].GetType() != typeof(System.DBNull))
            {
                entServicios.idbodega = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(System.DBNull))
            {
                entServicios.idDetalleOC = Convert.ToInt32(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(System.DBNull))
            {
                entServicios.idEstado = Convert.ToInt32(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(System.DBNull))
            {
                entServicios.idOrdenCompra = Convert.ToInt32(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(System.DBNull))
            {
                entServicios.id_centroCosto = Convert.ToInt32(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(System.DBNull))
            {
                entServicios.NroDocumento = obj[8].ToString();
            }
            if (obj[9].GetType() != typeof(System.DBNull))
            {
                entServicios.UsuarioCreador = Convert.ToInt32(obj[9].ToString());
            }

            return entServicios;


        }

    }
}