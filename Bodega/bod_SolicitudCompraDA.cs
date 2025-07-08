

namespace Datos
{
    using System;
    using Entidades;
    using System.Data.SqlClient;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Collections.Generic;
    public class bod_SolicitudCompraDA
    {

        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        bod_SolicitudCompra entSolicitudCompra;

        public int insertUpdate(bod_SolicitudCompra entSolicitud)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);
            try
            {
                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_insertUpdateSolicitudCompra", cnn);
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter param;
                param = new SqlParameter("@idSolicitud_Compra", SqlDbType.Int);
                param.SourceColumn = "idSolicitud_Compra";
                command.Parameters.Add(param);
                command.Parameters[0].Direction = ParameterDirection.Output;
                command.Parameters[0].Value = 0;
                param = new SqlParameter("@numSolicitud", SqlDbType.VarChar);
                param.Size = 50;
                param.SourceColumn = "numSolicitud";
                command.Parameters.Add(param);
                command.Parameters[1].Value = 0;
                param = new SqlParameter("@fechaEmision", SqlDbType.VarChar);
                param.Size = 13;
                param.SourceColumn = "fechaEmision";
                command.Parameters.Add(param);
                command.Parameters[2].Value = entSolicitud.fechaEmision;
                param = new SqlParameter("@tipoSolicitud", SqlDbType.Int);
                param.SourceColumn = "tipoSolicitud";
                command.Parameters.Add(param);
                command.Parameters[3].Value = entSolicitud.tipoSolicitud;
                param = new SqlParameter("@descripcion", SqlDbType.VarChar);
                param.Size = 150;
                param.SourceColumn = "descripcion";
                command.Parameters.Add(param);
                command.Parameters[4].Value = entSolicitud.descripcion;
                param = new SqlParameter("@idUsuario", SqlDbType.Int);
                param.SourceColumn = "idUsuario";
                command.Parameters.Add(param);
                command.Parameters[5].Value = entSolicitud.idUsuario;
                param = new SqlParameter("@estado", SqlDbType.Int);
                param.SourceColumn = "estado";
                command.Parameters.Add(param);
                command.Parameters[6].Value = entSolicitud.estado;
                param = new SqlParameter("@UsuarioAprobador", SqlDbType.Int);
                param.SourceColumn = "UsuarioAprobador";
                command.Parameters.Add(param);
                command.Parameters[7].Value = entSolicitud.UsuarioAprobador;
                param = new SqlParameter("@fechaAprobacion", SqlDbType.VarChar);
                param.Size = 13;
                param.SourceColumn = "fechaAprobacion";
                command.Parameters.Add(param);
                command.Parameters[8].Value = entSolicitud.fechaAprobacion;
                param = new SqlParameter("@idbodega", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idbodega";
                command.Parameters.Add(param);
                command.Parameters[9].Value = entSolicitud.idbodega;
                param = new SqlParameter("@idSolicitud", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idSolicitud";
                command.Parameters.Add(param);
                command.Parameters[10].Value = entSolicitud.idSolicitud_Compra;

                if (entSolicitud.observacion == null)
                    entSolicitud.observacion = "";


                param = new SqlParameter("@observacion", SqlDbType.VarChar);
                param.Size = 50;
                param.SourceColumn = "@observacion";
                command.Parameters.Add(param);
                command.Parameters[11].Value = entSolicitud.observacion;

                if (entSolicitud.comentarioRechazo == null)
                    entSolicitud.comentarioRechazo = "";
                param = new SqlParameter("@comentarioRechazo", SqlDbType.VarChar);
                param.Size = 50;
                param.SourceColumn = "comentarioRechazo";
                command.Parameters.Add(param);
                command.Parameters[12].Value = entSolicitud.comentarioRechazo;

                param = new SqlParameter("@familia", SqlDbType.VarChar);
                param.Size = 150;
                param.SourceColumn = "familia";
                command.Parameters.Add(param);
                command.Parameters[13].Value = entSolicitud.familia;


                command.ExecuteNonQuery();

                int idSolicitud = Convert.ToInt32(command.Parameters["@idSolicitud_Compra"].Value);

                return idSolicitud;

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

        public DataTable bod_reporteSolicitudCompra(int mes, int ano, int idbodega, string tip)
        {

            SqlConnection cnn;

            cnn = new SqlConnection(cadenaConexion);
            //
            SqlCommand command;
            cnn.Open();
            if (tip == "Old")
                  command = new SqlCommand("Bod_ReporteSolicitudes", cnn);
            else
                  command = new SqlCommand("Bod_ReporteSolicitudesNew", cnn);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter("@mes", SqlDbType.Int, 50, "mes"));
            command.Parameters[0].Value = mes;
            command.Parameters.Add(new SqlParameter("@ano", SqlDbType.Int, 50, "ano"));
            command.Parameters[1].Value = ano;
            command.Parameters.Add(new SqlParameter("@idbodega", SqlDbType.Int, 50, "ano"));
            command.Parameters[2].Value = idbodega;

            DbDataReader reader = (DbDataReader)command.ExecuteReader();
            DataTable dat = new DataTable();
            try
            {


                dat.Load(reader);

                return dat;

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

        public void CerrarSolicitud(string idsolicitud, string detalle)
        {

            SqlConnection cnn = new SqlConnection(cadenaConexion);
            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_SolicitudCerrar", cnn);
                command.CommandType = CommandType.StoredProcedure;



                SqlParameter param;

                param = new SqlParameter("@idSolicitud_Compra", SqlDbType.Int);
                param.SourceColumn = "idSolicitud_Compra";
                command.Parameters.Add(param);
                command.Parameters[0].Value = idsolicitud;
                param = new SqlParameter("@observacion", SqlDbType.VarChar);
                param.SourceColumn = "observacion";
                command.Parameters.Add(param);
                command.Parameters[1].Value = detalle;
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
        public string EliminarSolicitud(int idsolicitud, string observacion, string usuario)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);
            string retorno;
            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_get_Bit_SolicitudEliminar", cnn);
                command.CommandType = CommandType.StoredProcedure;



                SqlParameter param;

                param = new SqlParameter("@idSolicitud_Compra", SqlDbType.Int);
                param.SourceColumn = "idSolicitud_Compra";
                command.Parameters.Add(param);
                command.Parameters[0].Value = idsolicitud;
                param = new SqlParameter("@observacion", SqlDbType.VarChar);
                param.SourceColumn = "observacion";
                command.Parameters.Add(param);
                command.Parameters[1].Value = observacion;
                param = new SqlParameter("@usuario", SqlDbType.VarChar);
                param.SourceColumn = "usuario";
                command.Parameters.Add(param);
                command.Parameters[2].Value = usuario;
                param = new SqlParameter("@retorno", SqlDbType.Int);
                param.SourceColumn = "retorno";
                command.Parameters.Add(param);
                command.Parameters[3].Direction = ParameterDirection.Output;
                command.Parameters[3].Value = 0;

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
                //cnn.Close();

                throw error;
            }
            finally
            {

                cnn.Close();



            }

        }
        public void Borrar(int iddetalle)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);
            try
            {
                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_EliminarDetalleSolicitud", cnn);
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter param;
                param = new SqlParameter("@Id", SqlDbType.Int);
                param.SourceColumn = "Id";
                command.Parameters.Add(param);
                command.Parameters[0].Value = iddetalle;
                command.ExecuteNonQuery();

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
        public bod_SolicitudCompra BuscarbyIDSolicitud(int idSolicitud)
        {
            entSolicitudCompra = new bod_SolicitudCompra();
            SqlConnection cnn;

            cnn = new SqlConnection(cadenaConexion);
            //
            cnn.Open();
            SqlCommand command = new SqlCommand("Bod_get_Bit_BuscarbyIDSolicitud", cnn);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(new SqlParameter("@idSolicitud", SqlDbType.Int, 50, "idSolicitud"));
            command.Parameters[0].Value = idSolicitud;
            DbDataReader reader = (DbDataReader)command.ExecuteReader();

            try
            {
                // check if reader hase any value then return true otherwise return false
                while (reader.Read())
                {

                    object[] obj = new object[reader.FieldCount];

                    reader.GetValues(obj);

                    entSolicitudCompra = ReadEntityTraeListadoSolicitud(obj);
                }
                reader.Close();

                return entSolicitudCompra;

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
        public IList<bod_SolicitudCompra> getListadoSolicitudes(string desde, string hasta, string numSolicitud, string tipoSolicitud, string estado, string solicitadoPor, int pagina, out int cantRegistros, int filas)
        {
            List<bod_SolicitudCompra> listSolicitudes = new List<bod_SolicitudCompra>();
            bod_SolicitudCompra retorno = new bod_SolicitudCompra();
            SqlConnection cnn;

            cnn = new SqlConnection(cadenaConexion);
            //
            cnn.Open();

            SqlCommand command = new SqlCommand("Bod_get_Bit_ListaSolicitud", cnn);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter("@desde", SqlDbType.VarChar, 50, "desde"));
            command.Parameters[0].Value = desde;
            command.Parameters.Add(new SqlParameter("@hasta", SqlDbType.VarChar, 50, "hasta"));
            command.Parameters[1].Value = hasta;
            command.Parameters.Add(new SqlParameter("@numSolicitud", SqlDbType.VarChar, 50, "numSolicitud"));
            command.Parameters[2].Value = numSolicitud;
            command.Parameters.Add(new SqlParameter("@tipoSolicitud", SqlDbType.VarChar, 50, "tipoSolicitud"));
            command.Parameters[3].Value = tipoSolicitud;
            command.Parameters.Add(new SqlParameter("@estado", SqlDbType.VarChar, 50, "estado"));
            command.Parameters[4].Value = estado;
            command.Parameters.Add(new SqlParameter("@solicitadoPor", SqlDbType.VarChar, 50, "solicitadoPor"));
            command.Parameters[5].Value = solicitadoPor;
            command.Parameters.Add(new SqlParameter("@pagina", SqlDbType.Int, 50, "pagina"));
            command.Parameters[6].Value = pagina;

            command.Parameters.Add(new SqlParameter("@cantRegistros", SqlDbType.Int, 50, "cantRegistros"));
            command.Parameters[7].Direction = ParameterDirection.Output;
            command.Parameters[7].Value = 0;
            command.Parameters.Add(new SqlParameter("@filas", SqlDbType.Int, 50, "filas"));
            command.Parameters[8].Value = filas;

            DbDataReader reader = (DbDataReader)command.ExecuteReader();
            try
            {
                // check if reader hase any value then return true otherwise return false
                while (reader.Read())
                {

                    object[] obj = new object[reader.FieldCount];

                    reader.GetValues(obj);

                    retorno = ReadEntityTraeListadoSolicitud(obj);

                    listSolicitudes.Add(retorno);

                }
                reader.Close();
                cantRegistros = Convert.ToInt32(command.Parameters[7].Value);

                return listSolicitudes;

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
        private bod_SolicitudCompra ReadEntityTraeListadoSolicitud(object[] obj)
        {
            entSolicitudCompra = new bod_SolicitudCompra();


            if (obj[0].GetType() != typeof(System.DBNull))
            {
                entSolicitudCompra.idSolicitud_Compra = Convert.ToInt32(obj[0].ToString());
            }

            if (obj[1].GetType() != typeof(System.DBNull))
            {
                entSolicitudCompra.numSolicitud = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(System.DBNull))
            {
                entSolicitudCompra.descripcion = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(System.DBNull))
            {
                entSolicitudCompra.estado = Convert.ToInt32(obj[3].ToString());


            }
            if (obj[4].GetType() != typeof(System.DBNull))
            {
                entSolicitudCompra.fechaAprobacion = obj[4].ToString();
            }
            if (obj[5].GetType() != typeof(System.DBNull))
            {
                entSolicitudCompra.fechaEmision = obj[5].ToString();
            }
            if (obj[6].GetType() != typeof(System.DBNull))
            {
                entSolicitudCompra.idbodega = Convert.ToInt32(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(System.DBNull))
            {
                entSolicitudCompra.tipoSolicitud = Convert.ToInt32(obj[7].ToString());

            }
            if (obj[8].GetType() != typeof(System.DBNull))
            {
                entSolicitudCompra.UsuarioAprobador = Convert.ToInt32(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(System.DBNull))
            {
                entSolicitudCompra.usuario = obj[9].ToString();
            }
            if (obj[10].GetType() != typeof(System.DBNull))
            {
                entSolicitudCompra.bodega = obj[10].ToString();
            }

            if (obj[11].GetType() != typeof(System.DBNull))
            {
                entSolicitudCompra.estadodes = obj[11].ToString();
            }
            if (obj[12].GetType() != typeof(System.DBNull))
            {
                entSolicitudCompra.tipoDes = obj[12].ToString();
            }
            if (obj[13].GetType() != typeof(System.DBNull))
            {
                entSolicitudCompra.idUsuario = Convert.ToInt32(obj[13].ToString());
            }
            try
            {
                if (obj[14].GetType() != typeof(System.DBNull))
                {
                    entSolicitudCompra.observacion = obj[14].ToString();
                }
            }
            catch (Exception error)
            {
                throw error;
            }
            try
            {
                if (obj[15].GetType() != typeof(System.DBNull))
                {
                    entSolicitudCompra.codBodega = Convert.ToInt32(obj[15].ToString());
                }
            }
#pragma warning disable CS0168 // La variable 'error' se ha declarado pero nunca se usa
            catch (Exception error)
#pragma warning restore CS0168 // La variable 'error' se ha declarado pero nunca se usa
            {
            }
            if (obj[16].GetType() != typeof(System.DBNull))
            {
                entSolicitudCompra.familia = obj[16].ToString();
            }
            return entSolicitudCompra;
        }


    }

}
