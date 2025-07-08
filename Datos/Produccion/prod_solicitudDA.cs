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
    public class prod_solicitudDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;


        public prod_solicitud BucarDetbyId(int id)
        {

            prod_solicitud entSolicitud = new prod_solicitud();
            SqlConnection cnn;
            cnn = new SqlConnection(cadenaConexion);
            cnn.Open();

            SqlCommand command = new SqlCommand("prod_get_SolicitudDetallebyID", cnn);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter("@id", SqlDbType.Int, 50, "id"));
            command.Parameters[0].Value = id;

            DbDataReader reader = (DbDataReader)command.ExecuteReader();
            try
            {

                while (reader.Read())
                {
                    object[] obj = new object[reader.FieldCount];

                    reader.GetValues(obj);

                    entSolicitud = ReadEntitySolicitudes(obj);

                } return entSolicitud;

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
        public prod_cobros buscaCobrosbyID(string id)
        {
            prod_cobros entCobros = new prod_cobros();
            SqlConnection cnn;
            cnn = new SqlConnection(cadenaConexion);
            cnn.Open();

            SqlCommand command = new SqlCommand("prod_get_CobrosbyID", cnn);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter("@id", SqlDbType.Int, 50, "id"));
            command.Parameters[0].Value = id;

            DbDataReader reader = (DbDataReader)command.ExecuteReader();
            try
            {

                while (reader.Read())
                {
                    object[] obj = new object[reader.FieldCount];

                    reader.GetValues(obj);

                    entCobros = ReadEntityEntCobros(obj);

                } return entCobros;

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
        public prod_solicitud BucarbyId(int id)
        {

            prod_solicitud entSolicitud = new prod_solicitud();
            SqlConnection cnn;
            cnn = new SqlConnection(cadenaConexion);
            cnn.Open();

            SqlCommand command = new SqlCommand("prod_get_SolicitudbyID", cnn);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter("@id", SqlDbType.Int, 50, "id"));
            command.Parameters[0].Value = id;

            DbDataReader reader = (DbDataReader)command.ExecuteReader();
            try
            {

                while (reader.Read())
                {
                    object[] obj = new object[reader.FieldCount];

                    reader.GetValues(obj);

                    entSolicitud = ReadEntityEntSolicitudes(obj);

                } return entSolicitud;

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
       public int EliminarByIdDetalle(string iddetalle)
        {
            int retorno = 0;

            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();

                SqlCommand command = new SqlCommand("EliminarByIdDetalleSolicitud", cnn);
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter param;
                 
                param = new SqlParameter("@iddetalle", SqlDbType.Int);
                param.SourceColumn = "iddetalle";
                command.Parameters.Add(param);
                command.Parameters[0].Value = iddetalle;
                command.ExecuteNonQuery();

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

            return retorno;

        }
        public string insertupdateSolicitud(prod_solicitud entSolicitud)
        {

            string id = "";
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {
                cnn.Open();
                SqlCommand command = new SqlCommand("Prod_insertupdateSolicitud", cnn);
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter param;

                param = new SqlParameter("@id", SqlDbType.Int);
                param.SourceColumn = "id";
                command.Parameters.Add(param);
                command.Parameters[0].Direction = ParameterDirection.Output;
                command.Parameters[0].Value = entSolicitud.id;

                param = new SqlParameter("@contacto", SqlDbType.VarChar);
                param.SourceColumn = "contacto";
                command.Parameters.Add(param);
                command.Parameters[1].Value = entSolicitud.contacto;

                param = new SqlParameter("@estado", SqlDbType.VarChar);
                param.SourceColumn = "estado";
                command.Parameters.Add(param);
                command.Parameters[2].Value = entSolicitud.estado;

                param = new SqlParameter("@fechacreacion", SqlDbType.DateTime);
                param.SourceColumn = "fechacreacion";
                command.Parameters.Add(param);
                command.Parameters[3].Value = entSolicitud.fechacreacion;

                param = new SqlParameter("@fonocontacto", SqlDbType.VarChar);
                param.SourceColumn = "fonocontacto";
                command.Parameters.Add(param);
                command.Parameters[4].Value = entSolicitud.fonocontacto;

                param = new SqlParameter("@id_cliente", SqlDbType.Int);
                param.SourceColumn = "id_cliente";
                command.Parameters.Add(param);
                command.Parameters[5].Value = entSolicitud.id_cliente;

                param = new SqlParameter("@id_usuarioAprobador", SqlDbType.Int);
                param.SourceColumn = "id_usuarioAprobador";
                command.Parameters.Add(param);
                command.Parameters[6].Value = entSolicitud.id_usuarioAprobador;

                param = new SqlParameter("@id_usuarioCreador", SqlDbType.Int);
                param.SourceColumn = "id_usuarioCreador";
                command.Parameters.Add(param);
                command.Parameters[7].Value = entSolicitud.id_usuarioCreador;

                param = new SqlParameter("@mailcontacto", SqlDbType.VarChar);
                param.SourceColumn = "mailcontacto";
                command.Parameters.Add(param);
                command.Parameters[8].Value = entSolicitud.mailcontacto;
                param = new SqlParameter("@id_registro", SqlDbType.Int);
                param.SourceColumn = "@id_registro";
                command.Parameters.Add(param);
                command.Parameters[9].Value = entSolicitud.@id;
                command.ExecuteNonQuery();

                id = command.Parameters["@id"].Value.ToString();
                return id;
            }
            catch (SqlException error)
            {
                //cnn.Close();
                id = "0";
                 throw error;
            }
            finally
            {
                cnn.Close();


            }

        }

        public List<prod_solicitud> getListadoSolicitudesPendOT(string desde, string hasta, string numSolicitud, string estado, string idcliente)
        {
            List<prod_solicitud> listSolicitudes = new List<prod_solicitud>();
            prod_solicitud retorno = new prod_solicitud();
            SqlConnection cnn;

            cnn = new SqlConnection(cadenaConexion);
            //
            cnn.Open();

            SqlCommand command = new SqlCommand("Prod_get_ListaSolViajePendOT", cnn);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter("@desde", SqlDbType.VarChar, 50, "desde"));
            command.Parameters[0].Value = desde;
            command.Parameters.Add(new SqlParameter("@hasta", SqlDbType.VarChar, 50, "hasta"));
            command.Parameters[1].Value = hasta;
            command.Parameters.Add(new SqlParameter("@numSolicitud", SqlDbType.VarChar, 50, "numSolicitud"));
            command.Parameters[2].Value = numSolicitud;
            command.Parameters.Add(new SqlParameter("@estado", SqlDbType.VarChar, 50, "estado"));
            command.Parameters[3].Value = estado;
            command.Parameters.Add(new SqlParameter("@idcliente", SqlDbType.VarChar, 50, "idcliente"));
            command.Parameters[4].Value = idcliente;




            DbDataReader reader = (DbDataReader)command.ExecuteReader();



            try
            {
                // check if reader hase any value then return true otherwise return false
                while (reader.Read())
                {

                    object[] obj = new object[reader.FieldCount];

                    reader.GetValues(obj);

                    retorno = ReadEntityListSolicitudesPendOT(obj);

                    listSolicitudes.Add(retorno);

                }
                //reader.Close();

                return listSolicitudes;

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

        public List<prod_solicitud> getListadoSolicitudes(string desde, string hasta, string numSolicitud, string estado, string idcliente)
        {
             
            List<prod_solicitud> listSolicitudes = new List<prod_solicitud>();
            prod_solicitud retorno = new prod_solicitud();
            SqlConnection cnn;

            cnn = new SqlConnection(cadenaConexion);
            //
            cnn.Open();

            SqlCommand command = new SqlCommand("Prod_get_ListaSolViaje", cnn);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter("@desde", SqlDbType.VarChar, 50, "desde"));
            command.Parameters[0].Value = desde;
            command.Parameters.Add(new SqlParameter("@hasta", SqlDbType.VarChar, 50, "hasta"));
            command.Parameters[1].Value = hasta;
            command.Parameters.Add(new SqlParameter("@numSolicitud", SqlDbType.VarChar, 50, "numSolicitud"));
            command.Parameters[2].Value = numSolicitud;
            command.Parameters.Add(new SqlParameter("@estado", SqlDbType.VarChar, 50, "estado"));
            command.Parameters[3].Value = estado;
            command.Parameters.Add(new SqlParameter("@idcliente", SqlDbType.VarChar, 50, "idcliente"));
            command.Parameters[4].Value = idcliente;




            DbDataReader reader = (DbDataReader)command.ExecuteReader();



            try
            {
                // check if reader hase any value then return true otherwise return false
                while (reader.Read())
                {

                    object[] obj = new object[reader.FieldCount];

                    reader.GetValues(obj);

                    retorno = ReadEntityListSolicitudes(obj);

                    listSolicitudes.Add(retorno);

                }
                //reader.Close();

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

                reader.Dispose();

            }



        }

        public void InsertUpdateCostos(string id, double almacenamiento, double devVacio, double estadia, double otro, double ruta, double segunda, double tercera, double underslung, string cobro_detalle)
        {

            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Prod_InsertUpdateCostos", cnn);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter param;

                param = new SqlParameter("@id", SqlDbType.Int);
                param.SourceColumn = "id";
                command.Parameters.Add(param);
                command.Parameters[0].Value = id;
                param = new SqlParameter("@cobro_almacenamiento", SqlDbType.Decimal);
                param.SourceColumn = "cobro_almacenamiento";
                command.Parameters.Add(param);
                command.Parameters[1].Value = almacenamiento;
                param = new SqlParameter("@cobro_devVacio", SqlDbType.Decimal);
                param.SourceColumn = "cobro_devVacio";
                command.Parameters.Add(param);
                command.Parameters[2].Value = devVacio;
                param = new SqlParameter("@cobro_estadia", SqlDbType.Decimal);
                param.SourceColumn = "cobro_estadia";
                command.Parameters.Add(param);
                command.Parameters[3].Value = estadia;
                param = new SqlParameter("@cobro_otro", SqlDbType.Decimal);
                param.SourceColumn = "cobro_otro";
                command.Parameters.Add(param);
                command.Parameters[4].Value = otro;
                param = new SqlParameter("@cobro_ruta", SqlDbType.Decimal);
                param.SourceColumn = "cobro_ruta";
                command.Parameters.Add(param);
                command.Parameters[5].Value = ruta;
                param = new SqlParameter("@cobro_segunda", SqlDbType.Decimal);
                param.SourceColumn = "cobro_segunda";
                command.Parameters.Add(param);
                command.Parameters[6].Value = segunda;
                param = new SqlParameter("@cobro_tercera", SqlDbType.Decimal);
                param.SourceColumn = "cobro_tercera";
                command.Parameters.Add(param);
                command.Parameters[7].Value = tercera;

                param = new SqlParameter("@cobro_underslung", SqlDbType.Decimal);
                param.SourceColumn = "cobro_underslung";
                command.Parameters.Add(param);
                command.Parameters[8].Value = underslung;
                param = new SqlParameter("@cobro_detalle", SqlDbType.VarChar);
                param.SourceColumn = "cobro_detalle";
                command.Parameters.Add(param);
                command.Parameters[9].Value = cobro_detalle;

                command.ExecuteNonQuery();


            }
            catch (SqlException error)
            {
                //cnn.Close();
                id = "0";
                 throw error;
            }
            finally
            {
                cnn.Close();

            }
        }
        public string AsignarNumSolicitud(int idUsuarioCreador)
        {

            string id = "";
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Prod_AsignarNumSolicitud", cnn);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter param;

                param = new SqlParameter("@id", SqlDbType.Int);
                param.SourceColumn = "id";
                command.Parameters.Add(param);

                command.Parameters[0].Direction = ParameterDirection.Output;
                command.Parameters[0].Value = 0;
                param = new SqlParameter("@idUsuarioCreador", SqlDbType.Int);
                param.SourceColumn = "idUsuarioCreador";
                command.Parameters.Add(param);
                command.Parameters[1].Value = idUsuarioCreador;
                command.ExecuteNonQuery();

                id = command.Parameters["@id"].Value.ToString();
                return id;
            }
            catch (SqlException error)
            {
                //cnn.Close();
                id = "0";
                 throw error;
            }
            finally
            {
                cnn.Close();

            }
        }
        public void insertupdateDetalleSolicitud(prod_Detallesolicitud entDetallesolicitud)
        {

            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {
                        

                cnn.Open();
                SqlCommand command = new SqlCommand("Prod_insertupdateDetalleSolicitud", cnn);
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter param;
                param = new SqlParameter("@idusuario", SqlDbType.Int);
                param.SourceColumn = "idusuario";
                command.Parameters.Add(param);
                command.Parameters[0].Value = entDetallesolicitud.idusuario;
                param = new SqlParameter("@idSolicitud", SqlDbType.Int);
                param.SourceColumn = "idSolicitud";
                command.Parameters.Add(param);
                command.Parameters[1].Value = entDetallesolicitud.idSolicitud;

                param = new SqlParameter("@tipServicio", SqlDbType.Int);
                param.SourceColumn = "tipServicio";
                command.Parameters.Add(param);
                command.Parameters[2].Value = entDetallesolicitud.tipServicio;

                param = new SqlParameter("@bookingBL", SqlDbType.VarChar);
                param.SourceColumn = "bookingBL";
                command.Parameters.Add(param);
                command.Parameters[3].Value = entDetallesolicitud.bookingBL;

                param = new SqlParameter("@nave", SqlDbType.VarChar);
                param.SourceColumn = "nave";
                command.Parameters.Add(param);
                command.Parameters[4].Value = entDetallesolicitud.nave;

                param = new SqlParameter("@salidaPuertDepo", SqlDbType.Int);
                param.SourceColumn = "salidaPuertDepo";
                command.Parameters.Add(param);
                command.Parameters[5].Value = entDetallesolicitud.salidaPuertDepo;
                param = new SqlParameter("@ruta", SqlDbType.VarChar);
                param.SourceColumn = "ruta";
                command.Parameters.Add(param);
                command.Parameters[6].Value = entDetallesolicitud.ruta;
                param = new SqlParameter("@tipoCarga", SqlDbType.VarChar);
                param.SourceColumn = "tipoCarga";
                command.Parameters.Add(param);
                command.Parameters[7].Value = entDetallesolicitud.tipoCarga;
                param = new SqlParameter("@tipoContenedor", SqlDbType.VarChar);
                param.SourceColumn = "tipoContenedor";
                command.Parameters.Add(param);
                command.Parameters[8].Value = entDetallesolicitud.tipoContenedor;

                param = new SqlParameter("@fecha_Inalmacen", SqlDbType.VarChar);
                param.SourceColumn = "fecha_Inalmacen";
                command.Parameters.Add(param);
                if (entDetallesolicitud.fecha_Inalmacen.Trim() == "")
                    entDetallesolicitud.fecha_Inalmacen = null;
                command.Parameters[9].Value = entDetallesolicitud.fecha_Inalmacen;
                param = new SqlParameter("@hora_ing_almacen", SqlDbType.VarChar);
                param.SourceColumn = "hora_ing_almacen";
                command.Parameters.Add(param);
                command.Parameters[10].Value = entDetallesolicitud.hora_ing_almacen;

                param = new SqlParameter("@fechaSalPuerto", SqlDbType.VarChar);
                param.SourceColumn = "fechaSalPuerto";
                command.Parameters.Add(param);
                if (entDetallesolicitud.fechaSalPuerto.Trim() == "")
                    entDetallesolicitud.fechaSalPuerto = null;
                command.Parameters[11].Value = entDetallesolicitud.fechaSalPuerto;
                param = new SqlParameter("@horaSalPuerto", SqlDbType.VarChar);
                param.SourceColumn = "horaSalPuerto";
                command.Parameters.Add(param);
                command.Parameters[12].Value = entDetallesolicitud.horaSalPuerto;


                param = new SqlParameter("@almacenamiento", SqlDbType.Int);
                param.SourceColumn = "almacenamiento";
                command.Parameters.Add(param);
                command.Parameters[13].Value = entDetallesolicitud.almacenamiento;
                param = new SqlParameter("@costoAlmacen", SqlDbType.Decimal);
                param.SourceColumn = "costoAlmacen";
                command.Parameters.Add(param);
                command.Parameters[14].Value = entDetallesolicitud.costoAlmacen;
                param = new SqlParameter("@fechaRetirar", SqlDbType.VarChar);
                param.SourceColumn = "fechaRetirar";
                command.Parameters.Add(param);
                if (entDetallesolicitud.fecharetirar.Trim() == "")
                    entDetallesolicitud.fecharetirar = null;
                command.Parameters[15].Value = entDetallesolicitud.fecharetirar;
                param = new SqlParameter("@horaRetirar", SqlDbType.VarChar);
                param.SourceColumn = "horaRetirar";
                command.Parameters.Add(param);
                command.Parameters[16].Value = entDetallesolicitud.horaretirar;
                param = new SqlParameter("@observacion", SqlDbType.VarChar);
                param.SourceColumn = "observacion";
                command.Parameters.Add(param);
                command.Parameters[17].Value = entDetallesolicitud.observacion;

                param = new SqlParameter("@iddetallesolicitud", SqlDbType.Int);
                param.SourceColumn = "iddetallesolicitud";
                command.Parameters.Add(param);
                command.Parameters[18].Value = entDetallesolicitud.iddetallesolicitud;
                param = new SqlParameter("@numcontenedor", SqlDbType.VarChar);
                param.SourceColumn = "numcontenedor";
                command.Parameters.Add(param);
                command.Parameters[19].Value = entDetallesolicitud.numcontenedor;

                param = new SqlParameter("@underland", SqlDbType.Int);
                param.SourceColumn = "underland";
                command.Parameters.Add(param);
                command.Parameters[20].Value = entDetallesolicitud.underland;
                param = new SqlParameter("@costoConexion", SqlDbType.Decimal);
                param.SourceColumn = "costoConexion";
                command.Parameters.Add(param);
                command.Parameters[21].Value = entDetallesolicitud.costoConexion;
                param = new SqlParameter("@ruta2", SqlDbType.VarChar);
                param.SourceColumn = "ruta2";
                command.Parameters.Add(param);
                command.Parameters[22].Value = entDetallesolicitud.ruta2;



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
        private prod_solicitud ReadEntityEntSolicitudes(object[] obj)
        {
            prod_solicitud entSolicitud = new prod_solicitud();
            entSolicitud.entdetSolicitud = new prod_Detallesolicitud();
            if (obj[0].GetType() != typeof(System.DBNull))
            {
                entSolicitud.id = Convert.ToInt32(obj[0].ToString());
            }

            if (obj[1].GetType() != typeof(System.DBNull))
            {
                entSolicitud.contacto = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(System.DBNull))
            {
                entSolicitud.estado = obj[2].ToString();
            }

            if (obj[3].GetType() != typeof(System.DBNull))
            {
                entSolicitud.fonocontacto = obj[3].ToString();
            }

            if (obj[4].GetType() != typeof(System.DBNull))
            {
                entSolicitud.id_cliente = Convert.ToInt32(obj[4].ToString());
            }

            if (obj[5].GetType() != typeof(System.DBNull))
            {
                entSolicitud.id_usuarioAprobador = Convert.ToInt32(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(System.DBNull))
            {
                entSolicitud.id_usuarioCreador = Convert.ToInt32(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(System.DBNull))
            {
                entSolicitud.mailcontacto = obj[7].ToString();
            }
            if (obj[8].GetType() != typeof(System.DBNull))
            {
                entSolicitud.obsCliente = obj[8].ToString();
            }

            if (obj[9].GetType() != typeof(System.DBNull))
            {
                entSolicitud.razonSocial = obj[9].ToString();
            }
            if (obj[10].GetType() != typeof(System.DBNull))
            {
                entSolicitud.fechacreacion = Convert.ToDateTime(obj[10].ToString());
            }
            return entSolicitud;


        }
        private prod_solicitud ReadEntitySolicitudes(object[] obj)
        {
            prod_solicitud entSolicitud = new prod_solicitud();
            entSolicitud.entdetSolicitud = new prod_Detallesolicitud();
            if (obj[0].GetType() != typeof(System.DBNull))
            {
                entSolicitud.id = Convert.ToInt32(obj[0].ToString());
            }

            if (obj[1].GetType() != typeof(System.DBNull))
            {
                entSolicitud.contacto = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(System.DBNull))
            {
                entSolicitud.estado = obj[2].ToString();
            }

            if (obj[3].GetType() != typeof(System.DBNull))
            {
                entSolicitud.fonocontacto = obj[3].ToString();
            }

            if (obj[4].GetType() != typeof(System.DBNull))
            {
                entSolicitud.id_cliente = Convert.ToInt32(obj[4].ToString());
            }

            if (obj[5].GetType() != typeof(System.DBNull))
            {
                entSolicitud.id_usuarioAprobador = Convert.ToInt32(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(System.DBNull))
            {
                entSolicitud.id_usuarioCreador = Convert.ToInt32(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(System.DBNull))
            {
                entSolicitud.mailcontacto = obj[7].ToString();
            }
            if (obj[8].GetType() != typeof(System.DBNull))
            {
                entSolicitud.obsCliente = obj[8].ToString();
            }

            if (obj[9].GetType() != typeof(System.DBNull))
            {
                entSolicitud.razonSocial = obj[9].ToString();
            }

            // Entidad Detalle

            if (obj[10].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.almacenamiento = obj[10].ToString();
            }
            if (obj[11].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.bookingBL = obj[11].ToString();
            }
            if (obj[12].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.costoAlmacen = Convert.ToDecimal(obj[12].ToString());
            }
            if (obj[13].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.costoConexion = Convert.ToDecimal(obj[13].ToString());
            }
            if (obj[14].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.estado = obj[14].ToString();
            }
            if (obj[15].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.fecha_Inalmacen = obj[15].ToString();
            }
            if (obj[16].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.fecharetirar = obj[16].ToString();
                entSolicitud.entdetSolicitud.fechaSalAlmacen = obj[16].ToString();
            }
            if (obj[17].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.horaretirar = obj[17].ToString();
                entSolicitud.entdetSolicitud.horaSalAlmacen = obj[17].ToString();
            }
            if (obj[18].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.iddetallesolicitud = Convert.ToInt32(obj[18].ToString());
            }
            if (obj[19].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.nave = obj[19].ToString();
            }
            if (obj[20].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.numcontenedor = obj[20].ToString();
            }
            if (obj[21].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.observacion = obj[21].ToString();
            }
            if (obj[22].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.ruta = obj[22].ToString();
            }
            if (obj[23].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.tipoCarga = obj[23].ToString();
            }
            if (obj[24].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.tipoContenedor = obj[24].ToString();
            }
            if (obj[25].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.tipServicio = Convert.ToInt32(obj[25].ToString());
            }
            if (obj[26].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.underland = obj[26].ToString();
            }
            if (obj[27].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.fechaSalPuerto = obj[27].ToString();
            }
            if (obj[28].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.horaSalPuerto = obj[28].ToString();
            }
            if (obj[29].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.hora_ing_almacen = obj[29].ToString();
            }

            if (obj[30].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.idPrincipal =Convert.ToInt32( obj[30].ToString());
            }
            if (obj[31].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.ruta2 = obj[31].ToString();
            }
            return entSolicitud;


        }
        private prod_solicitud ReadEntityListSolicitudes(object[] obj)
        {
            prod_solicitud entSolicitud = new prod_solicitud();
            entSolicitud.entdetSolicitud = new prod_Detallesolicitud();


            if (obj[0].GetType() != typeof(System.DBNull))
            {
                entSolicitud.id = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(System.DBNull))
            {
                entSolicitud.razonSocial = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(System.DBNull))
            {
                entSolicitud.contacto = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(System.DBNull))
            {
                entSolicitud.fonocontacto = obj[3].ToString();
            }
            if (obj[4].GetType() != typeof(System.DBNull))
            {
                entSolicitud.fechacreacion = Convert.ToDateTime(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(System.DBNull))
            {

                if (obj[5].ToString() == "0")
                {
                    entSolicitud.estado = "En Creación";

                }
                else
                    if (obj[5].ToString().Equals("1"))
                    {
                        entSolicitud.estado = "Pendiente OT";

                    }
                    else
                        if (obj[5].ToString() == "2")
                        {
                            entSolicitud.estado = "En Proceso";

                        }
                        else
                            if (obj[5].ToString() == "3")
                            {
                                entSolicitud.estado = "Finalizada";

                            }
            }

            return entSolicitud;
        }
        private prod_cobros ReadEntityEntCobros(object[] obj)
        {
            prod_cobros entCobros = new prod_cobros();

            if (obj[0].GetType() != typeof(System.DBNull))
            {
                entCobros.id = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(System.DBNull))
            {
                entCobros.cobro_almacenamiento = Convert.ToDecimal(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(System.DBNull))
            {
                entCobros.cobro_devVacio = Convert.ToDecimal(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(System.DBNull))
            {
                entCobros.cobro_estadia = Convert.ToDecimal(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(System.DBNull))
            {
                entCobros.cobro_otro = Convert.ToDecimal(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(System.DBNull))
            {
                entCobros.cobro_ruta = Convert.ToDecimal(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(System.DBNull))
            {
                entCobros.cobro_segundaP = Convert.ToDecimal(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(System.DBNull))
            {
                entCobros.cobro_TerceraP = Convert.ToDecimal(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(System.DBNull))
            {
                entCobros.cobro_Underslung = Convert.ToDecimal(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(System.DBNull))
            {
                entCobros.observacion = obj[9].ToString();
            }
            if (obj[11].GetType() != typeof(System.DBNull))
            {
                entCobros.id_solicitud = Convert.ToInt32(obj[11].ToString());
            }

            return entCobros;
        }
        private prod_solicitud ReadEntityListSolicitudesPendOT(object[] obj)
        {
            prod_solicitud entSolicitud = new prod_solicitud();
            entSolicitud.entdetSolicitud = new prod_Detallesolicitud();


            if (obj[0].GetType() != typeof(System.DBNull))
            {
                entSolicitud.id = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(System.DBNull))
            {
                entSolicitud.razonSocial = obj[1].ToString();
            }

            if (obj[2].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.salidaPuertDepo = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.tipoContenedor = obj[3].ToString();

            }
            if (obj[4].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.numcontenedor = obj[4].ToString();
            }
            if (obj[5].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.nave = obj[5].ToString();
            }
            if (obj[6].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.bookingBL = obj[6].ToString();
            }

            if (obj[7].GetType() != typeof(System.DBNull))
            {
                entSolicitud.entdetSolicitud.fecharetirar = obj[7].ToString();
            }
                
            if (obj[8].GetType() != typeof(System.DBNull))
            {
                entSolicitud.iddetallesolicitud = Convert.ToInt32(obj[8].ToString());
                entSolicitud.entdetSolicitud.iddetallesolicitud = Convert.ToInt32(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(System.DBNull))
            {

                entSolicitud.entdetSolicitud.ruta = obj[9].ToString();
            }
    
            if (obj[10].GetType() != typeof(System.DBNull))
            {

                entSolicitud.fechacreacion =Convert.ToDateTime( obj[10].ToString());
            }
            if (obj[11].GetType() != typeof(System.DBNull))
            {

                entSolicitud.estado =  obj[11].ToString() ;
            }
           if (obj[12].GetType() != typeof(System.DBNull))
           {
               entSolicitud.entdetSolicitud.underland = obj[12].ToString();
           }

            return entSolicitud;
        }

         
    }
}
