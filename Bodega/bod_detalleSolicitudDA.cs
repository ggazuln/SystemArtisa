

namespace Datos
{
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;
    using Entidades;
    public class bod_detalleSolicitudDA
    {   bod_detalleSolicitud entdetSolicitud;
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;
        public bod_detalleSolicitud Buscar(int iddetalle)
        {
            {
                entdetSolicitud = new bod_detalleSolicitud();


                SqlConnection cnn;
                cnn = new SqlConnection(cadenaConexion);
                cnn.Open();

                SqlCommand command = new SqlCommand("Bod_BuscarDetalleSolicitudId", cnn);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int, 50, "Id"));
                command.Parameters[0].Value = iddetalle;
                DbDataReader reader = (DbDataReader)command.ExecuteReader();

                try
                {
                    // check if reader hase any value then return true otherwise return false
                    while (reader.Read())
                    {
                        object[] obj = new object[reader.FieldCount];
                        reader.GetValues(obj);
                        entdetSolicitud = ReadentDetalleSolicitud(obj);

                    } return entdetSolicitud;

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
        public void ActualizarCantidad(bod_detalleSolicitud entDetalleSolicitud)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_actualizarCantidadSolicitud", cnn);
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter param;
                param = new SqlParameter("@Id", SqlDbType.Int);
                param.SourceColumn = "Id";
                command.Parameters.Add(param);
                command.Parameters[0].Value = entDetalleSolicitud.idDetalleSolicitud;
                param = new SqlParameter("@cantidad", SqlDbType.Int);
                param.SourceColumn = "cantidad";
                command.Parameters.Add(param);
                command.Parameters[1].Value = entDetalleSolicitud.cantidad;
                param = new SqlParameter("@numsolicitud", SqlDbType.Int);
                param.SourceColumn = "numsolicitud";
                command.Parameters.Add(param);
                command.Parameters[2].Value = entDetalleSolicitud.numSolicitud;
                param = new SqlParameter("@cantSolicitada", SqlDbType.Int);
                param.SourceColumn = "cantSolicitada";
                command.Parameters.Add(param);
                command.Parameters[3].Value = entDetalleSolicitud.cantSolicitada;
                param = new SqlParameter("@detalleGasto", SqlDbType.VarChar);
                param.SourceColumn = "detalleGasto";
                command.Parameters.Add(param);
                command.Parameters[4].Value = entDetalleSolicitud.detalleGasto;
                command.ExecuteNonQuery();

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
        private bod_detalleSolicitud ReadentDetalleSolicitud(object[] obj)
        {
            bod_detalleSolicitud entDet = new bod_detalleSolicitud();

            if (obj[0].GetType() != typeof(System.DBNull))
            {
                entDet.idDetalleSolicitud = Convert.ToInt32(obj[0].ToString()); ;
            }
            if (obj[1].GetType() != typeof(System.DBNull))
            {
                entDet.cantidad = Convert.ToInt32(obj[1].ToString()); ;
            }
            if (obj[2].GetType() != typeof(System.DBNull))
            {
                entDet.detalleGasto = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(System.DBNull))
            {
                entDet.numSolicitud = obj[3].ToString();
            }
            if (obj[4].GetType() != typeof(System.DBNull))
            {
                entDet.codigo = obj[4].ToString();
            }
            if (obj[5].GetType() != typeof(System.DBNull))
            {
                entDet.estado = Convert.ToBoolean(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(System.DBNull))
            {
                entDet.estadoOT = Convert.ToBoolean(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(System.DBNull))
            {
                entDet.cantidadBO = Convert.ToInt32(obj[7].ToString()); ;
            }
            if (obj[8].GetType() != typeof(System.DBNull))
            {
                entDet.cantSalida = Convert.ToInt32(obj[8].ToString()); ;
            }
            if (obj[9].GetType() != typeof(System.DBNull))
            {
                entDet.cantSolicitada = Convert.ToInt32(obj[9].ToString()); ;
            }
            if (obj[10].GetType() != typeof(System.DBNull))
            {
                entDet.producto = obj[10].ToString();
            }

            return entDet;

        }
        public string EliminarSolicitud(string idsolicitud, string iddetalleSolicitud)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);
            string retorno;
            try
            {
                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_get_Bit_SolicituddetEliminar", cnn);
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter param;
                param = new SqlParameter("@idsolicitud", SqlDbType.Int);
                param.SourceColumn = "idsolicitud";
                command.Parameters.Add(param);
                command.Parameters[0].Value = idsolicitud;
                param = new SqlParameter("@iddetalleSolicitud", SqlDbType.VarChar);
                param.SourceColumn = "iddetalleSolicitud";
                command.Parameters.Add(param);
                command.Parameters[1].Value = iddetalleSolicitud;
                param = new SqlParameter("@retorno", SqlDbType.Int);
                param.SourceColumn = "retorno";
                command.Parameters.Add(param);
                command.Parameters[2].Direction = ParameterDirection.Output;
                command.Parameters[2].Value = 0;

                command.ExecuteNonQuery();
                retorno = command.Parameters["@retorno"].Value.ToString();

                if (String.IsNullOrEmpty(retorno))
                {
                    retorno = "0";
                }

                return retorno;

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
        public   bod_detalleSolicitud BuscarbycodPordidSol(string id_producto, string id_solicitud)
        {


            bod_detalleSolicitud entdetSolicitud = new bod_detalleSolicitud();

            entdetSolicitud = null;
            SqlConnection cnn;
            cnn = new SqlConnection(cadenaConexion);
            cnn.Open();
            SqlCommand command = new SqlCommand("Bod_BuscarDetalleSolicitudProdSol", cnn);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(new SqlParameter("@id_producto", SqlDbType.Int, 50, "id_producto"));
            command.Parameters[0].Value = id_producto;
            command.Parameters.Add(new SqlParameter("@id_solicitud", SqlDbType.Int, 50, "id_solicitud"));
            command.Parameters[1].Value = id_solicitud;
            DbDataReader reader = (DbDataReader)command.ExecuteReader();

            try
            {
                // check if reader hase any value then return true otherwise return false
                while (reader.Read())
                {
                    object[] obj = new object[reader.FieldCount];

                    reader.GetValues(obj);

                    entdetSolicitud = ReadentDetalle(obj);

                } return entdetSolicitud;

            }

            catch
            (Exception error)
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
        private static bod_detalleSolicitud ReadentDetalle(object[] obj)
        {
            bod_detalleSolicitud entDet = new bod_detalleSolicitud();
            if (obj[0].GetType() != typeof(System.DBNull))
            {
                entDet.idDetalleSolicitud = Convert.ToInt32(obj[0].ToString()); ;
            }
            if (obj[1].GetType() != typeof(System.DBNull))
            {
                entDet.cantidad = Convert.ToInt32(obj[1].ToString()); ;
            }
            if (obj[2].GetType() != typeof(System.DBNull))
            {
                entDet.detalleGasto = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(System.DBNull))
            {
                entDet.numSolicitud = obj[3].ToString();
            }
            if (obj[4].GetType() != typeof(System.DBNull))
            {
                entDet.codigo = obj[4].ToString();
            }
            if (obj[5].GetType() != typeof(System.DBNull))
            {
                entDet.estado = Convert.ToBoolean(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(System.DBNull))
            {
                entDet.estadoOT = Convert.ToBoolean(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(System.DBNull))
            {
                entDet.cantidadBO = Convert.ToInt32(obj[7].ToString()); ;
            }
            if (obj[8].GetType() != typeof(System.DBNull))
            {
                entDet.cantSalida = Convert.ToInt32(obj[8].ToString()); ;
            }
            if (obj[9].GetType() != typeof(System.DBNull))
            {
                entDet.cantSolicitada = Convert.ToInt32(obj[9].ToString()); ;
            }
            if (obj[10].GetType() != typeof(System.DBNull))
            {
                entDet.producto = obj[10].ToString();
            }

            return entDet;
        } 
        public void insUpdateDetalle(bod_detalleSolicitud entDetallSol)
        {

            SqlConnection cnn = new SqlConnection(cadenaConexion);
            try
            {
                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_insUpdateDetalle", cnn);
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter param;
                param = new SqlParameter("@cantidad", SqlDbType.Int);
                param.SourceColumn = "cantidad";
                command.Parameters.Add(param);
                command.Parameters[0].Value = entDetallSol.cantidad;
                param = new SqlParameter("@cantidadBO", SqlDbType.Int);
                param.SourceColumn = "cantidadBO";
                command.Parameters.Add(param);
                command.Parameters[1].Value = entDetallSol.cantidadBO;
                param = new SqlParameter("@codigo", SqlDbType.VarChar, 50);
                param.SourceColumn = "codigo";
                command.Parameters.Add(param);
                command.Parameters[2].Value = entDetallSol.codigo;
                param = new SqlParameter("@detalleGasto", SqlDbType.VarChar, 150);
                param.SourceColumn = "detalleGasto";
                command.Parameters.Add(param);
                command.Parameters[3].Value = entDetallSol.detalleGasto;
                param = new SqlParameter("@estado", SqlDbType.Bit, 150);
                param.SourceColumn = "estado";
                command.Parameters.Add(param);
                command.Parameters[4].Value = entDetallSol.estado;
                param = new SqlParameter("@estadoOT", SqlDbType.Bit, 150);
                param.SourceColumn = "estadoOT";
                command.Parameters.Add(param);
                command.Parameters[5].Value = entDetallSol.estadoOT;
                param = new SqlParameter("@numSolicitud", SqlDbType.Int, 150);
                param.SourceColumn = "numSolicitud";
                command.Parameters.Add(param);
                command.Parameters[6].Value = entDetallSol.numSolicitud;
                param = new SqlParameter("@iddetalle", SqlDbType.Int, 150);
                param.SourceColumn = "iddetalle";
                command.Parameters.Add(param);
                command.Parameters[7].Value = entDetallSol.idDetalleSolicitud;
                param = new SqlParameter("@cantSalida", SqlDbType.Int, 150);
                param.SourceColumn = "cantSalida";
                command.Parameters.Add(param);
                command.Parameters[8].Value = entDetallSol.cantSalida;
                param = new SqlParameter("@alternativo", SqlDbType.VarChar, 300);
                param.SourceColumn = "alternativo";
                command.Parameters.Add(param);
                command.Parameters[9].Value = entDetallSol.alternativo;
                command.ExecuteNonQuery();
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
        public void CrearSolOT(bod_detalleSolicitud entDetallSol)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);
            try
            {
                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_crearDetalleSolicitudOT", cnn);
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter param;
                param = new SqlParameter("@cantidad", SqlDbType.Int);
                param.SourceColumn = "cantidad";
                command.Parameters.Add(param);
                command.Parameters[0].Value = entDetallSol.cantidad;
                param = new SqlParameter("@cantidadBO", SqlDbType.Int);
                param.SourceColumn = "cantidadBO";
                command.Parameters.Add(param);
                command.Parameters[1].Value = entDetallSol.cantidadBO;
                param = new SqlParameter("@codigo", SqlDbType.VarChar, 50);
                param.SourceColumn = "codigo";
                command.Parameters.Add(param);
                command.Parameters[2].Value = entDetallSol.codigo;
                param = new SqlParameter("@detalleGasto", SqlDbType.VarChar, 150);
                param.SourceColumn = "detalleGasto";
                command.Parameters.Add(param);
                command.Parameters[3].Value = entDetallSol.detalleGasto;
                param = new SqlParameter("@estado", SqlDbType.Bit, 150);
                param.SourceColumn = "estado";
                command.Parameters.Add(param);
                command.Parameters[4].Value = entDetallSol.estado;
                param = new SqlParameter("@estadoOT", SqlDbType.Bit, 150);
                param.SourceColumn = "estadoOT";
                command.Parameters.Add(param);
                command.Parameters[5].Value = entDetallSol.estadoOT;
                param = new SqlParameter("@numSolicitud", SqlDbType.Int, 150);
                param.SourceColumn = "numSolicitud";
                command.Parameters.Add(param);
                command.Parameters[6].Value = entDetallSol.numSolicitud;
                command.ExecuteNonQuery();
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
        public bool ExisteProductoenSolicitud(string CodProducto, string idSolicitud)
        { 
            SqlConnection cnn; 
            cnn = new SqlConnection(cadenaConexion);
            cnn.Open();
            try
            { 
                SqlCommand command = new SqlCommand("Bod_get_Bit_ExistProductoSolicitud", cnn);
                command.CommandType = CommandType.StoredProcedure; 
                command.Parameters.Add(new SqlParameter("@CodProducto", SqlDbType.VarChar, 50, "CodProducto"));
                command.Parameters[0].Value = CodProducto;
                command.Parameters.Add(new SqlParameter("@idSolicitud", SqlDbType.VarChar, 50, "idSolicitud"));
                command.Parameters[1].Value = idSolicitud;

                DbDataReader reader = (DbDataReader)command.ExecuteReader();
                if (reader.Read())
                { 
                    return true;
                } 
                else
                    return false; 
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
    }
}