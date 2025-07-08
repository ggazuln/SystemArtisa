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
    public class prod_rendicion_viajeDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;


//        public prod_orden_trabajo BucarbyId(int id)
//        {

//            prod_orden_trabajo entOrdenTrabajo = new prod_orden_trabajo();
//            SqlConnection cnn;
//            cnn = new SqlConnection(cadenaConexion);
//            cnn.Open();

//            SqlCommand command = new SqlCommand("prod_get_OrdenTrabajobyID", cnn);
//            command.CommandType = CommandType.StoredProcedure;

//            command.Parameters.Add(new SqlParameter("@id", SqlDbType.Int, 50, "id"));
//            command.Parameters[0].Value = id;

//            DbDataReader reader = (DbDataReader)command.ExecuteReader();
//            try
//            {

//                while (reader.Read())
//                {
//                    object[] obj = new object[reader.FieldCount];

//                    reader.GetValues(obj);

//                    entOrdenTrabajo = ReadEntityOT(obj);

//                } return entOrdenTrabajo;

//            }
//            catch (Exception error)
//            {
//                throw error;
//            }

//            finally
//            {
//                cnn.Close();

//                reader.Dispose();
//            }


//        }
//        public prod_rendicion_viaje BucarbyIdOT(int idOT)
//        {

//            prod_rendicion_viaje entRendicion = new prod_rendicion_viaje();
//            SqlConnection cnn;
//            cnn = new SqlConnection(cadenaConexion);
//            cnn.Open();

//            SqlCommand command = new SqlCommand("prod_get_RendicionTrabajobyIdOt", cnn);
//            command.CommandType = CommandType.StoredProcedure;

//            command.Parameters.Add(new SqlParameter("@id", SqlDbType.Int, 50, "id"));
//            command.Parameters[0].Value = idOT;

//            DbDataReader reader = (DbDataReader)command.ExecuteReader();
//            try
//            {

//                while (reader.Read())
//                {
//                    object[] obj = new object[reader.FieldCount];

//                    reader.GetValues(obj);

//                    entRendicion = ReadEntityRendicion(obj);

//                } return entRendicion;

//            }
//            catch (Exception error)
//            {
//                throw error;
//            }

//            finally
//            {
//                cnn.Close();

//                reader.Dispose();
//            }
//        }

//        public string buscarMontoaRendir(string idrendicion)
//        {
//            string monto = "0";
//            SqlConnection cnn;
//            cnn = new SqlConnection(cadenaConexion);
//            cnn.Open();

//            SqlCommand command = new SqlCommand("prod_get_MontoaRendir", cnn);
//            command.CommandType = CommandType.StoredProcedure;

//            command.Parameters.Add(new SqlParameter("@idrendicion", SqlDbType.Int, 50, "id"));
//            command.Parameters[0].Value = idrendicion;

//            DbDataReader reader = (DbDataReader)command.ExecuteReader();
//            try
//            {

//                while (reader.Read())
//                {
//                    object[] obj = new object[reader.FieldCount];

//                    reader.GetValues(obj);

//                    monto = obj[0].ToString();

//                } return monto;

//            }
//#pragma warning disable CS0168 // La variable 'error' se ha declarado pero nunca se usa
//            catch (Exception error)
//#pragma warning restore CS0168 // La variable 'error' se ha declarado pero nunca se usa
//            {
//                //cnn.Close();

//                return "0";
//            }

//            finally
//            {
//                cnn.Close();

//                reader.Dispose();
//            }

//        }
//        public string insertarOrdenTrabajoRendicion(int idOrden, int rendicion)
//        {
//            string id = "";
//            SqlConnection cnn = new SqlConnection(cadenaConexion);

//            try
//            {
//                cnn.Open();
//                SqlCommand command = new SqlCommand("insertupdateTrabajoRendicion", cnn);
//                command.CommandType = CommandType.StoredProcedure;
//                SqlParameter param;
//                param = new SqlParameter("@id_rendicion", SqlDbType.Int);
//                param.SourceColumn = "id_rendicion";
//                command.Parameters.Add(param);
//                command.Parameters[0].Value = rendicion;

//                param = new SqlParameter("@id_orden_trabajo", SqlDbType.Int);
//                param.SourceColumn = "id_orden_trabajo";
//                command.Parameters.Add(param);
//                command.Parameters[1].Value = idOrden;
//                command.ExecuteNonQuery();

//                return "ok";


//            }
//            catch (Exception error)
//            {
//                //cnn.Close();
//                id = error.Message;
//                return id;
//            }
//            finally
//            {
//                cnn.Close();


//            }
//        }
//        public string insertupdateRendicion(prod_rendicion_viaje entRendicion)
//        {
//            string id = "";
//            SqlConnection cnn = new SqlConnection(cadenaConexion);

//            try
//            {
//                cnn.Open();
//                SqlCommand command = new SqlCommand("insertupdateRendicion", cnn);
//                command.CommandType = CommandType.StoredProcedure;
//                SqlParameter param;

//                if (entRendicion.adjuntaguia == null)
//                    entRendicion.adjuntaguia = "0";

//                command.Parameters.Add(new SqlParameter("@adjuntaguia", SqlDbType.VarChar));
//                command.Parameters[0].Value = entRendicion.adjuntaguia;


//                param = new SqlParameter("@cant_dias", SqlDbType.Int);
//                param.SourceColumn = "cant_dias";
//                command.Parameters.Add(param);
//                command.Parameters[1].Value = entRendicion.cant_dias;

//                param = new SqlParameter("@cant_peajes", SqlDbType.Int);
//                param.SourceColumn = "cant_peajes";
//                command.Parameters.Add(param);
//                command.Parameters[2].Value = entRendicion.cant_peajes;

//                param = new SqlParameter("@detalleOTT", SqlDbType.VarChar);
//                param.SourceColumn = "detalleOTT";
//                command.Parameters.Add(param);
//                command.Parameters[3].Value = entRendicion.detalleOTT;

//                param = new SqlParameter("@estado", SqlDbType.VarChar);
//                param.SourceColumn = "estado";
//                command.Parameters.Add(param);
//                command.Parameters[4].Value = entRendicion.estado;

//                param = new SqlParameter("@fecha_llegada", SqlDbType.VarChar);
//                param.SourceColumn = "fecha_llegada";
//                command.Parameters.Add(param);
//                command.Parameters[5].Value = entRendicion.fecha_llegada;

//                param = new SqlParameter("@hora_llegada", SqlDbType.VarChar);
//                param.SourceColumn = "hora_llegada";
//                command.Parameters.Add(param);
//                command.Parameters[6].Value = entRendicion.hora_llegada;

//                param = new SqlParameter("@fecha_salida", SqlDbType.VarChar);
//                param.SourceColumn = "fecha_salida";
//                command.Parameters.Add(param);
//                command.Parameters[7].Value = entRendicion.fecha_salida;

//                param = new SqlParameter("@hora_salida", SqlDbType.VarChar);
//                param.SourceColumn = "hora_salida";
//                command.Parameters.Add(param);
//                command.Parameters[8].Value = entRendicion.hora_salida;

//                param = new SqlParameter("@id_rendicion", SqlDbType.Int);
//                param.SourceColumn = "id_rendicion";
//                command.Parameters.Add(param);
//                command.Parameters[9].Value = entRendicion.id_rendicion;

//                param = new SqlParameter("@kilometro_llegada", SqlDbType.Decimal);
//                param.SourceColumn = "kilometro_llegada";
//                command.Parameters.Add(param);
//                command.Parameters[10].Value = entRendicion.kilometro_llegada;

//                param = new SqlParameter("@kilometro_salida", SqlDbType.Decimal);
//                param.SourceColumn = "kilometro_salida";
//                command.Parameters.Add(param);
//                command.Parameters[11].Value = entRendicion.kilometro_salida;

//                param = new SqlParameter("@kilometro_total", SqlDbType.Decimal);
//                param.SourceColumn = "kilometro_total";
//                command.Parameters.Add(param);
//                command.Parameters[12].Value = entRendicion.kilometro_total;

//                param = new SqlParameter("@litros_petroleo", SqlDbType.VarChar);
//                param.SourceColumn = "litros_petroleo";
//                command.Parameters.Add(param);
//                command.Parameters[13].Value = entRendicion.litros_petroleo;
//                param = new SqlParameter("@observacion_gastos", SqlDbType.VarChar);
//                param.SourceColumn = "observacion_gastos";
//                command.Parameters.Add(param);
//                command.Parameters[14].Value = entRendicion.observacion_gastos;

//                param = new SqlParameter("@otros_gastos", SqlDbType.Decimal);
//                param.SourceColumn = "otros_gastos";
//                command.Parameters.Add(param);
//                command.Parameters[15].Value = entRendicion.otros_gastos;

//                param = new SqlParameter("@total_peajes", SqlDbType.Decimal);
//                param.SourceColumn = "total_peajes";
//                command.Parameters.Add(param);
//                command.Parameters[16].Value = entRendicion.total_peajes;

//                param = new SqlParameter("@total_petroleo", SqlDbType.Decimal);
//                param.SourceColumn = "total_petroleo";
//                command.Parameters.Add(param);
//                command.Parameters[17].Value = entRendicion.total_petroleo;

//                param = new SqlParameter("@id", SqlDbType.Int);
//                param.SourceColumn = "id";
//                command.Parameters.Add(param);
//                command.Parameters[18].Direction = ParameterDirection.Output;
//                command.Parameters[18].Value = entRendicion.id_rendicion;

//                param = new SqlParameter("@id_orden_trabajo", SqlDbType.Int);
//                param.SourceColumn = "id_orden_trabajo";
//                command.Parameters.Add(param);
//                command.Parameters[19].Value = entRendicion.id_id_orden_trabajo;

//                param = new SqlParameter("@porRendir", SqlDbType.Decimal);
//                param.SourceColumn = "porRendir";
//                command.Parameters.Add(param);
//                command.Parameters[20].Value = entRendicion.fondos_por_rendir;
                
//                command.ExecuteNonQuery();

//                id = command.Parameters["@id"].Value.ToString();
//                return id;


//            }
//            catch (Exception error)
//            {
//                //cnn.Close();
//                id = error.Message;
//                return id;
//            }
//            finally
//            {
//                cnn.Close();


//            }
//        }
//        //private prod_orden_trabajo ReadEntityOT(object[] obj)
//        //{
//        //    prod_orden_trabajo entOT = new prod_orden_trabajo();
//        //    entOT.entSolicitud = new prod_solicitud();


//        //    if (obj[0].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.id_orden_trabajo = Convert.ToInt32(obj[0].ToString());
//        //    }
//        //    if (obj[1].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.fechacreacion = obj[1].ToString();
//        //    }

//        //    if (obj[2].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.id_camion = Convert.ToInt32(obj[2].ToString());
//        //    }


//        //    if (obj[3].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.id_conductor = Convert.ToInt32(obj[3].ToString());
//        //    }
//        //    if (obj[4].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.fecha_salida = obj[4].ToString();
//        //    }
//        //    if (obj[5].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.hora_salida = obj[5].ToString();
//        //    }

//        //    if (obj[6].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.kilometro_salida = Convert.ToDecimal(obj[6].ToString());
//        //    }
//        //    if (obj[7].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.id_rampla = Convert.ToInt32(obj[7].ToString());
//        //    }
//        //    if (obj[8].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.num_guia = obj[8].ToString();
//        //    }
//        //    if (obj[9].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.estado = obj[9].ToString();
//        //    }
//        //    if (obj[10].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.tipo_carga = Convert.ToInt32(obj[10].ToString());
//        //    }

//        //    if (obj[11].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.num_contenedor = obj[11].ToString();
//        //    }
//        //    if (obj[12].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.tipo_contenedor = Convert.ToInt32(obj[12].ToString());
//        //    }
//        //    if (obj[13].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.cant_carga = Convert.ToDecimal(obj[13].ToString());
//        //    }

//        //    if (obj[14].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.unidad = Convert.ToInt32(obj[14].ToString());
//        //    }
//        //    if (obj[15].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.usuario_creador = Convert.ToInt32(obj[15].ToString());
//        //    }
//        //    if (obj[16].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.entSolicitud.id = Convert.ToInt32(obj[16].ToString());
//        //    }
//        //    if (obj[17].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.numcamion = obj[17].ToString();
//        //    }
//        //    if (obj[18].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.camion = obj[18].ToString();
//        //    }
//        //    if (obj[19].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.numrampla = obj[19].ToString();
//        //    }
//        //    if (obj[20].GetType() != typeof(System.DBNull))
//        //    {
//        //        entOT.rampla = obj[20].ToString();
//        //    }


//        //    return entOT;


//        //}
//        //private prod_rendicion_viaje ReadEntityRendicion(object[] obj)
//        //{
//        //    prod_rendicion_viaje entRend = new prod_rendicion_viaje();
//        //    if (obj[0].GetType() != typeof(System.DBNull))
//        //    {
//        //        entRend.id_rendicion = Convert.ToInt32(obj[0].ToString());
//        //    }

//        //    if (obj[1].GetType() != typeof(System.DBNull))
//        //    {
//        //        entRend.fechacreacion = Convert.ToDateTime(obj[1].ToString());
//        //    }
//        //    if (obj[2].GetType() != typeof(System.DBNull))
//        //    {
//        //        entRend.fecha_llegada = Convert.ToDateTime(obj[2].ToString());
//        //    }
//        //    if (obj[3].GetType() != typeof(System.DBNull))
//        //    {
//        //        entRend.hora_llegada = obj[3].ToString();
//        //    }

//        //    if (obj[4].GetType() != typeof(System.DBNull))
//        //    {
//        //        entRend.estado = obj[4].ToString();
//        //    }
//        //    if (obj[5].GetType() != typeof(System.DBNull))
//        //    {
//        //        entRend.adjuntaguia = obj[5].ToString();
//        //    }
//        //    if (obj[6].GetType() != typeof(System.DBNull))
//        //    {
//        //        entRend.cant_dias = Convert.ToInt32(obj[6].ToString());
//        //    }
//        //    if (obj[7].GetType() != typeof(System.DBNull))
//        //    {
//        //        entRend.cant_peajes = Convert.ToInt32(obj[7].ToString());
//        //    }
//        //    if (obj[8].GetType() != typeof(System.DBNull))
//        //    {
//        //        entRend.detalleOTT = obj[8].ToString();
//        //    }
//        //    if (obj[9].GetType() != typeof(System.DBNull))
//        //    {
//        //        entRend.fecha_salida = Convert.ToDateTime(obj[9].ToString());
//        //    }
//        //    if (obj[10].GetType() != typeof(System.DBNull))
//        //    {
//        //        entRend.hora_salida = obj[10].ToString();
//        //    }

//        //    if (obj[11].GetType() != typeof(System.DBNull))
//        //    {
//        //        entRend.kilometro_llegada = Convert.ToDecimal(obj[11].ToString());
//        //    }

//        //    if (obj[12].GetType() != typeof(System.DBNull))
//        //    {
//        //        entRend.kilometro_salida = Convert.ToDecimal(obj[12].ToString());
//        //    }
//        //    if (obj[13].GetType() != typeof(System.DBNull))
//        //    {
//        //        entRend.kilometro_total = Convert.ToDecimal(obj[13].ToString());
//        //    }
//        //    if (obj[14].GetType() != typeof(System.DBNull))
//        //    {
//        //        entRend.litros_petroleo = obj[14].ToString();
//        //    }
//        //    if (obj[15].GetType() != typeof(System.DBNull))
//        //    {
//        //        entRend.observacion_gastos = obj[15].ToString();
//        //    }
//        //    if (obj[16].GetType() != typeof(System.DBNull))
//        //    {
//        //        entRend.otros_gastos = Convert.ToDecimal(obj[16].ToString());
//        //    }
//        //    if (obj[17].GetType() != typeof(System.DBNull))
//        //    {
//        //        entRend.total_peajes = Convert.ToDecimal(obj[17].ToString());
//        //    }
//        //    if (obj[18].GetType() != typeof(System.DBNull))
//        //    {
//        //        entRend.total_petroleo = Convert.ToDecimal(obj[18].ToString());
//        //    }
//        //    if (obj[19].GetType() != typeof(System.DBNull))
//        //    {
//        //        entRend.fondos_por_rendir = Convert.ToDecimal(obj[19].ToString());
//        //    }
//        //    return entRend;
//        //}

    }
}
