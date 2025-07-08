

namespace Datos
{
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;
    using Entidades;
    public class bod_salidaDA
    {

        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;




        public bod_Salida BuscarbyIDSalida(int idSalida)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);
            bod_Salida salida = new bod_Salida();
            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_BuscarSalidabyID", cnn);
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter param;
                param = new SqlParameter("@idSalida", SqlDbType.Int);
                param.SourceColumn = "idSalida";
                command.Parameters.Add(param);
                command.Parameters[0].Value = idSalida;

                SqlDataReader reader = command.ExecuteReader();


                while (reader.Read())
                {
                    object[] obj = new object[reader.FieldCount];

                    reader.GetValues(obj);

                    salida = ReadEntitySalida(obj);

                }

                //cnn.Close();
                return salida;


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

        public string ActivarSalida(string idsalida)
        {
            try
            {
                SqlConnection cnn = new SqlConnection(cadenaConexion);
                try
                {
                    cnn.Open();
                    SqlCommand command = new SqlCommand("Bod_ActivarSalidabyId", cnn);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlParameter param;
                    param = new SqlParameter("@idsalida", SqlDbType.Int);
                    param.SourceColumn = "idsalida";
                    command.Parameters.Add(param);
                    command.Parameters[0].Value = idsalida;

                    param = new SqlParameter("@retorno", SqlDbType.VarChar, 100);
                    param.SourceColumn = "retorno";
                    command.Parameters.Add(param);
                    command.Parameters[1].Direction = ParameterDirection.Output;
                    command.Parameters[1].Value = "ok";
                    command.ExecuteNonQuery();

                    string retorno = command.Parameters["@retorno"].Value.ToString();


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

            catch (Exception error)
            {
                throw error;
            }
        }

        public void CheckSalidaDetalle(int iddetalle, bool chk)
        {
            try
            {
                SqlConnection cnn = new SqlConnection(cadenaConexion);
                try
                {
                    cnn.Open();
                    SqlCommand command = new SqlCommand("bod_checkDetallaSalida", cnn);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlParameter param;
                    param = new SqlParameter("@iddetalle", SqlDbType.Int);
                    param.SourceColumn = "iddetalle";
                    command.Parameters.Add(param);
                    command.Parameters[0].Value = iddetalle;
                    param = new SqlParameter("@estado", SqlDbType.Int);
                    param.SourceColumn = "estado";
                    command.Parameters.Add(param);
                    command.Parameters[1].Value =chk;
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

            catch (Exception error)
            {
                throw error;
            }
        }

        public string AnularSalida(string idsalida)
        {
            try
            {
                SqlConnection cnn = new SqlConnection(cadenaConexion);
                try
                {
                    cnn.Open();
                    SqlCommand command = new SqlCommand("Bod_AnularSalidabyId", cnn);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlParameter param;
                    param = new SqlParameter("@idsalida", SqlDbType.Int);
                    param.SourceColumn = "idsalida";
                    command.Parameters.Add(param);
                    command.Parameters[0].Value = idsalida;

                    param = new SqlParameter("@retorno", SqlDbType.VarChar, 100);
                    param.SourceColumn = "retorno";
                    command.Parameters.Add(param);
                    command.Parameters[1].Direction = ParameterDirection.Output;
                    command.Parameters[1].Value = "ok";
                    command.ExecuteNonQuery();

                    string retorno = command.Parameters["@retorno"].Value.ToString();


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

            catch (Exception error)
            {
                throw error;
            }
        }

        public void EliminarSalida(int idsalida)
        {
            try
            {
                SqlConnection cnn = new SqlConnection(cadenaConexion);
                try
                {
                    cnn.Open();
                    SqlCommand command = new SqlCommand("Bod_EliminarSalidabyId", cnn);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlParameter param;
                    param = new SqlParameter("@idsalida", SqlDbType.Int);
                    param.SourceColumn = "idsalida";
                    command.Parameters.Add(param);
                    command.Parameters[0].Value = idsalida;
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

            catch (Exception error)
            {
                throw error;
            }
        }

       
        public void ActualizarEstado(bool estado, int idsalida)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_actualizarEstadoSalida", cnn);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter param;

                param = new SqlParameter("@estado", SqlDbType.Bit);
                param.SourceColumn = "estado";
                command.Parameters.Add(param);
                command.Parameters[0].Value = estado;
                param = new SqlParameter("@idsalida", SqlDbType.Int);
                param.SourceColumn = "idsalida";
                command.Parameters.Add(param);
                command.Parameters[1].Value = idsalida;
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

        private static bod_Salida ReadEntitySalida(object[] obj)
        {

            bod_Salida entSalida = new bod_Salida();
            //
            if (obj[0].GetType() != typeof(System.DBNull))
            {
                entSalida.idSalida = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(System.DBNull))
            {
                entSalida.idUsuario = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(System.DBNull))
            {
                entSalida.idMovimiento = Convert.ToInt32(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(System.DBNull))
            {
                entSalida.idDocumento = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(System.DBNull))
            {
                entSalida.numeroDocumento = Convert.ToInt32(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(System.DBNull))
            {
                entSalida.fechaEmision = obj[5].ToString();
            }

            if (obj[6].GetType() != typeof(System.DBNull))
            {
                entSalida.Descripcion = obj[6].ToString();
            }
            if (obj[7].GetType() != typeof(System.DBNull))
            {
                entSalida.idUsuarioCreador = Convert.ToInt32(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(System.DBNull))
            {
                entSalida.idEstado = Convert.ToInt32(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(System.DBNull))
            {
                entSalida.idbodega = Convert.ToInt32(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(System.DBNull))
            {
                entSalida.ingreso = Convert.ToBoolean(obj[10].ToString());
            }
            if (obj[11].GetType() != typeof(System.DBNull))
            {
                entSalida.numSolicitud = Convert.ToInt32(obj[11].ToString());
            }
            if (obj[12].GetType() != typeof(System.DBNull))
            {
                entSalida.UsuarioCreador = obj[12].ToString();
            }
            try {
                if (obj[13].GetType() != typeof(System.DBNull))
                {
                    entSalida.UsuarioRetira = obj[13].ToString();
                }
            }
            catch (Exception u) { }
            return entSalida;

        }




        public void ActualizarSalida(bod_Salida salida)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_actualizarSalida", cnn);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter param;




                param = new SqlParameter("@idSalida", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idSalida";
                command.Parameters.Add(param);
                command.Parameters[0].Value = salida.idSalida;

                param = new SqlParameter("@idBodega", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idBodega";
                command.Parameters.Add(param);
                command.Parameters[1].Value = salida.idbodega;

                param = new SqlParameter("@idEstado", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idEstado";
                command.Parameters.Add(param);
                command.Parameters[2].Value = salida.idEstado;

                param = new SqlParameter("@idDocumento", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idDocumento";
                command.Parameters.Add(param);
                command.Parameters[3].Value = salida.idDocumento;

                param = new SqlParameter("@idMovimiento", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idMovimiento";
                command.Parameters.Add(param);
                command.Parameters[4].Value = salida.idMovimiento;

                param = new SqlParameter("@idUsuarioCreador", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idUsuarioCreador";
                command.Parameters.Add(param);
                command.Parameters[5].Value = salida.idUsuarioCreador;

                param = new SqlParameter("@idUsuario", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idUsuario";
                command.Parameters.Add(param);
                command.Parameters[6].Value = salida.idUsuario;

                param = new SqlParameter("@NroDocumento", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "NroDocumento";
                command.Parameters.Add(param);
                command.Parameters[7].Value = salida.numeroDocumento;
                param = new SqlParameter("@descripcion", SqlDbType.VarChar);
                param.Size = 250;
                param.SourceColumn = "descripcion";
                command.Parameters.Add(param);
                command.Parameters[8].Value = salida.Descripcion;
                param = new SqlParameter("@fecha", SqlDbType.VarChar);
                param.Size = 250;
                param.SourceColumn = "fecha";
                command.Parameters.Add(param);
                command.Parameters[9].Value = salida.fechaEmision;



                param = new SqlParameter("@numSolicitud", SqlDbType.Int);
                param.SourceColumn = "numSolicitud";
                command.Parameters.Add(param);
                command.Parameters[10].Value = salida.numSolicitud;



                param = new SqlParameter("@ingreso", SqlDbType.Int);
                param.SourceColumn = "ingreso";
                command.Parameters.Add(param);
                command.Parameters[11].Value = salida.ingreso;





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

        public void CrearSalida(out int idsalida, bod_Salida entSalida)
        {
            idsalida = 0;
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_CreaNuevSalida", cnn);
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter param;
                param = new SqlParameter("@idSalida", SqlDbType.Int);
                param.SourceColumn = "idSalida";
                command.Parameters.Add(param);
                command.Parameters[0].Direction = ParameterDirection.Output;
                command.Parameters[0].Value = 0;

                param = new SqlParameter("@idBodega", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idBodega";
                command.Parameters.Add(param);
                command.Parameters[1].Value = entSalida.idbodega;

                param = new SqlParameter("@idEstado", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idEstado";
                command.Parameters.Add(param);
                command.Parameters[2].Value = entSalida.idEstado;

                param = new SqlParameter("@idDocumento", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idDocumento";
                command.Parameters.Add(param);
                command.Parameters[3].Value = entSalida.idDocumento;

                param = new SqlParameter("@idMovimiento", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idMovimiento";
                command.Parameters.Add(param);
                command.Parameters[4].Value = entSalida.idMovimiento;

                param = new SqlParameter("@idUsuarioCreador", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idUsuarioCreador";
                command.Parameters.Add(param);
                command.Parameters[5].Value = entSalida.idUsuarioCreador;

                param = new SqlParameter("@idUsuario", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idUsuario";
                command.Parameters.Add(param);
                command.Parameters[6].Value = entSalida.idUsuario;

                param = new SqlParameter("@NroDocumento", SqlDbType.Decimal);
                param.Size = 50;
                param.SourceColumn = "NroDocumento";
                command.Parameters.Add(param);
                command.Parameters[7].Value = entSalida.numeroDocumento;
                param = new SqlParameter("@descripcion", SqlDbType.VarChar);
                param.Size = 250;
                param.SourceColumn = "descripcion";
                command.Parameters.Add(param);
                command.Parameters[8].Value = entSalida.Descripcion;
                param = new SqlParameter("@fecha", SqlDbType.VarChar);
                param.Size = 250;
                param.SourceColumn = "fecha";
                command.Parameters.Add(param);
                command.Parameters[9].Value = entSalida.fechaEmision;
                param = new SqlParameter("@numSolicitud", SqlDbType.VarChar);
                param.Size = 250;
                param.SourceColumn = "numSolicitud";
                command.Parameters.Add(param);
                command.Parameters[10].Value = entSalida.numSolicitud;

                param = new SqlParameter("@tipoSalida", SqlDbType.Int);
                param.Size = 250;
                param.SourceColumn = "tipoSalida";
                command.Parameters.Add(param);
                command.Parameters[11].Value = entSalida.tipoSalida;

                command.ExecuteNonQuery();


                idsalida = Convert.ToInt32(command.Parameters["@idSalida"].Value);
            }
#pragma warning disable CS0168 // La variable 'error' se ha declarado pero nunca se usa
            catch (Exception error)
#pragma warning restore CS0168 // La variable 'error' se ha declarado pero nunca se usa
            {
                //cnn.Close();


            }
            finally
            {
                cnn.Close();

            }
        }




        public void ObtenSalidaOT(out string numCamion, out string numRampla, out string numCentCosto, string numOt)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            numCamion = "";
            numRampla = "";
            numCentCosto = "";
            try

            {

                cnn.Open();
                SqlCommand command = new SqlCommand("tall_obtenNumSalidaOT", cnn);
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter param;
                param = new SqlParameter("@numCamion", SqlDbType.VarChar);
                param.SourceColumn = "numCamion";
                param.Size = 100;
                command.Parameters.Add(param);
                command.Parameters[0].Direction = ParameterDirection.Output;
                command.Parameters[0].Value = 0;

                param = new SqlParameter("@numRampla", SqlDbType.VarChar);
                param.SourceColumn = "numRampla";
                param.Size = 100;
                command.Parameters.Add(param);
                command.Parameters[1].Direction = ParameterDirection.Output;
                command.Parameters[1].Value = 0;
                param = new SqlParameter("@numCentCosto", SqlDbType.VarChar);
                param.SourceColumn = "numCentCosto";
                param.Size = 100;
                command.Parameters.Add(param);

                command.Parameters[2].Direction = ParameterDirection.Output;
                command.Parameters[2].Value = 0;

                param = new SqlParameter("@numOt", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "numOt";
                command.Parameters.Add(param);
                command.Parameters[3].Value = numOt;
                command.ExecuteNonQuery();


                numCamion = command.Parameters["@numCamion"].Value.ToString();
                numRampla = command.Parameters["@numRampla"].Value.ToString();
                numCentCosto = command.Parameters["@numCentCosto"].Value.ToString();

            }
#pragma warning disable CS0168 // La variable 'error' se ha declarado pero nunca se usa
            catch (Exception error)
#pragma warning restore CS0168 // La variable 'error' se ha declarado pero nunca se usa
            {
                //cnn.Close();


            }
            finally
            {
                cnn.Close();

            }
        }
    }
}
