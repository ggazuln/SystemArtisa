using Entidades.Produccion;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos.Produccion
{
    public class prod_detalle_gastosDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public String insertDetalleGastos(prod_detalle_gastos entdetGastos)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("prod_insertupdateDetalleGastos", cnn);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter param;

                param = new SqlParameter("@id_orden_trabajo", SqlDbType.BigInt);
                param.SourceColumn = "id_orden_trabajo";
                command.Parameters.Add(param);
                command.Parameters[0].Value = entdetGastos.id_orden_trabajo;

                param = new SqlParameter("@idDetalleGasto", SqlDbType.Int);
                param.SourceColumn = "@idDetalleGasto";
                command.Parameters.Add(param);

                command.Parameters[1].Direction = ParameterDirection.Output;
                command.Parameters[1].Value = entdetGastos.idDetalleGasto;
                
                param = new SqlParameter("@fecha", SqlDbType.DateTime);
                param.SourceColumn = "fecha";
                command.Parameters.Add(param);
                command.Parameters[2].Value = entdetGastos.fecha;
                
                param = new SqlParameter("@nroPejaes", SqlDbType.Int);
                param.SourceColumn = "nroPejaes";
                command.Parameters.Add(param);
                command.Parameters[3].Value = entdetGastos.nroPejaes;


                param = new SqlParameter("@nroDias", SqlDbType.Int);
                param.SourceColumn = "nroDias";
                command.Parameters.Add(param);
                command.Parameters[4].Value = entdetGastos.nroDias;


                param = new SqlParameter("@totalPeajes", SqlDbType.BigInt);
                param.SourceColumn = "totalPeajes";
                command.Parameters.Add(param);
                command.Parameters[5].Value = entdetGastos.totalPeajes;

                param = new SqlParameter("@totalViaticos", SqlDbType.BigInt);
                param.SourceColumn = "totalViaticos";
                command.Parameters.Add(param);
                command.Parameters[6].Value = entdetGastos.totalViaticos;

                param = new SqlParameter("@totalCarga", SqlDbType.BigInt);
                param.SourceColumn = "totalCarga";
                command.Parameters.Add(param);
                command.Parameters[7].Value = entdetGastos.totalCarga;


                param = new SqlParameter("@Romana", SqlDbType.Float);
                param.SourceColumn = "Romana";
                command.Parameters.Add(param);
                command.Parameters[8].Value = entdetGastos.Romana;

                param = new SqlParameter("@Estacionamiento", SqlDbType.BigInt);
                param.SourceColumn = "Estacionamiento";
                command.Parameters.Add(param);
                command.Parameters[9].Value = entdetGastos.Estacionamiento;

                param = new SqlParameter("@otros", SqlDbType.BigInt);
                param.SourceColumn = "otros";
                command.Parameters.Add(param);
                command.Parameters[10].Value = entdetGastos.otros;

                param = new SqlParameter("@fondoRedimir", SqlDbType.BigInt);
                param.SourceColumn = "fondoRedimir";
                command.Parameters.Add(param);
                command.Parameters[11].Value = entdetGastos.fondoRedimir;

                param = new SqlParameter("@depositos1", SqlDbType.BigInt);
                param.SourceColumn = "depositos1";
                command.Parameters.Add(param);
                command.Parameters[12].Value = entdetGastos.depositos1;

                param = new SqlParameter("@depositos2", SqlDbType.BigInt);
                param.SourceColumn = "depositos2";
                command.Parameters.Add(param);
                command.Parameters[13].Value = entdetGastos.depositos2;

                param = new SqlParameter("@depositos3", SqlDbType.BigInt);
                param.SourceColumn = "depositos3";
                command.Parameters.Add(param);
                command.Parameters[14].Value = entdetGastos.depositos3;

                param = new SqlParameter("@depositos4", SqlDbType.BigInt);
                param.SourceColumn = "depositos4";
                command.Parameters.Add(param);
                command.Parameters[15].Value = entdetGastos.depositos4;

                param = new SqlParameter("@depositos5", SqlDbType.BigInt);
                param.SourceColumn = "depositos5";
                command.Parameters.Add(param);
                command.Parameters[16].Value = entdetGastos.depositos5;


                param = new SqlParameter("@totalRecibido", SqlDbType.BigInt);
                param.SourceColumn = "totalRecibido";
                command.Parameters.Add(param);
                command.Parameters[17].Value = entdetGastos.totalRecibido;

                param = new SqlParameter("@totalGastos", SqlDbType.BigInt);
                param.SourceColumn = "totalGastos";
                command.Parameters.Add(param);
                command.Parameters[18].Value = entdetGastos.totalGastos;

                param = new SqlParameter("@saldo", SqlDbType.BigInt);
                param.SourceColumn = "saldo";
                command.Parameters.Add(param);
                command.Parameters[19].Value = entdetGastos.saldo;

                param = new SqlParameter("@infracciones", SqlDbType.BigInt);
                param.SourceColumn = "infracciones";
                command.Parameters.Add(param);
                command.Parameters[20].Value = entdetGastos.infracciones;

                param = new SqlParameter("@incidentesViajes", SqlDbType.BigInt);
                param.SourceColumn = "incidentesViajes";
                command.Parameters.Add(param);
                command.Parameters[21].Value = entdetGastos.incidentesViajes;

                param = new SqlParameter("@incidentesCliente", SqlDbType.BigInt);
                param.SourceColumn = "incidentesCliente";
                command.Parameters.Add(param);
                command.Parameters[22].Value = entdetGastos.incidentesCliente;

                param = new SqlParameter("@comentarios", SqlDbType.BigInt);
                param.SourceColumn = "comentarios";
                command.Parameters.Add(param);
                command.Parameters[23].Value = entdetGastos.comentarios;

                command.ExecuteNonQuery();

                return command.Parameters["@idDetalleGasto"].Value.ToString();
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

        public void Eliminar(string idViaje, string idGasto)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("prod_eliminar_det_gastos", cnn);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter param;

                param = new SqlParameter("@id_viaje", SqlDbType.Int);
                param.SourceColumn = "id_viaje";
                command.Parameters.Add(param);
                command.Parameters[0].Value = idViaje;

                param = new SqlParameter("@idGasto", SqlDbType.Int);
                param.SourceColumn = "idGasto";
                command.Parameters.Add(param);
                command.Parameters[1].Value = idGasto;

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

        public string ActualizaEstado(string estado, string id)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("prod_updateEstadoViaje", cnn);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter param;



                param = new SqlParameter("@estado", SqlDbType.Int);
                param.SourceColumn = "estado";
                command.Parameters.Add(param);
                command.Parameters[0].Value = estado;

                param = new SqlParameter("@id", SqlDbType.Int);
                param.SourceColumn = "id";
                command.Parameters.Add(param);
                command.Parameters[1].Value = id;

                command.ExecuteNonQuery();

                return command.Parameters["@id"].Value.ToString();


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

        public prod_detalle_gastos BuscarbyID(string id_viaje, string id_gasto)
        {
            prod_detalle_gastos entDetOrdenTrabajo = new prod_detalle_gastos();
            SqlConnection cnn;
            cnn = new SqlConnection(cadenaConexion);
            cnn.Open();

            SqlCommand command = new SqlCommand("prod_get_DetGastosByID", cnn);
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(new SqlParameter("@id_viaje", SqlDbType.Int, 50, "id_viaje"));
            command.Parameters[0].Value = Convert.ToInt32(id_viaje);

            command.Parameters.Add(new SqlParameter("@id_gasto", SqlDbType.Int, 50, "id_gasto"));
            command.Parameters[1].Value = Convert.ToInt32(id_gasto);

            DbDataReader reader = (DbDataReader)command.ExecuteReader();
            try
            {

                while (reader.Read())
                {
                    object[] obj = new object[reader.FieldCount];

                    reader.GetValues(obj);

                    entDetOrdenTrabajo = ReadEntityDetOT(obj);

                }
                return entDetOrdenTrabajo;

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

        private prod_detalle_gastos ReadEntityDetOT(object[] obj)
        {
            prod_detalle_gastos entDetalle = new prod_detalle_gastos();

            if (obj[0].GetType() != typeof(System.DBNull))
            {
                entDetalle.id_orden_trabajo = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(System.DBNull))
            {
                entDetalle.idDetalleGasto = Convert.ToInt32(obj[1].ToString());
            }

            if (obj[2].GetType() != typeof(System.DBNull))
            {
                entDetalle.fecha = Convert.ToDateTime(obj[2].ToString());
            }

            if (obj[3].GetType() != typeof(System.DBNull))
            {
                entDetalle.nroPejaes = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(System.DBNull))
            {
                entDetalle.nroDias = Convert.ToInt32(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(System.DBNull))
            {
                entDetalle.totalPeajes = Convert.ToInt32(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(System.DBNull))
            {
                entDetalle.totalViaticos = Convert.ToInt32(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(System.DBNull))
            {
                entDetalle.totalCarga = Convert.ToInt32(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(System.DBNull))
            {
                entDetalle.Romana = Convert.ToInt32(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(System.DBNull))
            {
                entDetalle.Estacionamiento = Convert.ToInt32(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(System.DBNull))
            {
                entDetalle.otros = Convert.ToInt32(obj[9].ToString());
            }
            if (obj[11].GetType() != typeof(System.DBNull))
            {
                entDetalle.fondoRedimir = Convert.ToInt32(obj[11].ToString());
            }
            if (obj[12].GetType() != typeof(System.DBNull))
            {
                entDetalle.depositos1 = Convert.ToInt32(obj[12].ToString());
            }
            if (obj[13].GetType() != typeof(System.DBNull))
            {
                entDetalle.depositos2 = Convert.ToInt32(obj[13].ToString());
            }
            if (obj[14].GetType() != typeof(System.DBNull))
            {
                entDetalle.depositos3 = Convert.ToInt32(obj[14].ToString());
            }
            if (obj[15].GetType() != typeof(System.DBNull))
            {
                entDetalle.depositos4 = Convert.ToInt32(obj[15].ToString());
            }
            if (obj[16].GetType() != typeof(System.DBNull))
            {
                entDetalle.depositos5 = Convert.ToInt32(obj[16].ToString());
            }
            if (obj[17].GetType() != typeof(System.DBNull))
            {
                entDetalle.totalRecibido = Convert.ToInt32(obj[17].ToString());
            }
            if (obj[18].GetType() != typeof(System.DBNull))
            {
                entDetalle.totalGastos = Convert.ToInt32(obj[18].ToString());
            }
            if (obj[19].GetType() != typeof(System.DBNull))
            {
                entDetalle.saldo = Convert.ToInt32(obj[19].ToString());
            }
            if (obj[20].GetType() != typeof(System.DBNull))
            {
                entDetalle.infracciones = Convert.ToBoolean(obj[20].ToString());
            }
            if (obj[21].GetType() != typeof(System.DBNull))
            {
                entDetalle.incidentesViajes = Convert.ToBoolean(obj[21].ToString());
            }
            if (obj[22].GetType() != typeof(System.DBNull))
            {
                entDetalle.incidentesCliente = Convert.ToBoolean(obj[22].ToString());
            }

            if (obj[23].GetType() != typeof(System.DBNull))
            {
                entDetalle.d01 = Convert.ToBoolean(obj[23].ToString());
            }
            if (obj[24].GetType() != typeof(System.DBNull))
            {
                entDetalle.d02 = Convert.ToBoolean(obj[24].ToString());
            }
            if (obj[25].GetType() != typeof(System.DBNull))
            {
                entDetalle.d03 = Convert.ToBoolean(obj[25].ToString());
            }
            if (obj[26].GetType() != typeof(System.DBNull))
            {
                entDetalle.d04 = Convert.ToBoolean(obj[26].ToString());
            }
            if (obj[27].GetType() != typeof(System.DBNull))
            {
                entDetalle.d05 = Convert.ToBoolean(obj[27].ToString());
            }
            if (obj[28].GetType() != typeof(System.DBNull))
            {
                entDetalle.d06 = Convert.ToBoolean(obj[28].ToString());
            }
            if (obj[29].GetType() != typeof(System.DBNull))
            {
                entDetalle.d07 = Convert.ToBoolean(obj[29].ToString());
            }
            if (obj[30].GetType() != typeof(System.DBNull))
            {
                entDetalle.d08 = Convert.ToBoolean(obj[30].ToString());
            }
            if (obj[31].GetType() != typeof(System.DBNull))
            {
                entDetalle.d09 = Convert.ToBoolean(obj[31].ToString());
            }
            if (obj[32].GetType() != typeof(System.DBNull))
            {
                entDetalle.d10 = Convert.ToBoolean(obj[32].ToString());
            }

            if (obj[33].GetType() != typeof(System.DBNull))
            {
                entDetalle.d11 = Convert.ToBoolean(obj[33].ToString());
            }
            if (obj[34].GetType() != typeof(System.DBNull))
            {
                entDetalle.d12 = Convert.ToBoolean(obj[34].ToString());
            }
            if (obj[35].GetType() != typeof(System.DBNull))
            {
                entDetalle.d13 = Convert.ToBoolean(obj[35].ToString());
            }
            if (obj[36].GetType() != typeof(System.DBNull))
            {
                entDetalle.d14 = Convert.ToBoolean(obj[36].ToString());
            }
            if (obj[37].GetType() != typeof(System.DBNull))
            { 
                entDetalle.d15 = Convert.ToBoolean(obj[37].ToString());
            }
            if (obj[38].GetType() != typeof(System.DBNull))
            {
                entDetalle.d16 = Convert.ToBoolean(obj[38].ToString());
            }
            if (obj[39].GetType() != typeof(System.DBNull))
            {
                entDetalle.d17 = Convert.ToBoolean(obj[39].ToString());
            }
            if (obj[40].GetType() != typeof(System.DBNull))
            {
                entDetalle.d18 = Convert.ToBoolean(obj[40].ToString());
            }
            if (obj[41].GetType() != typeof(System.DBNull))
            {
                entDetalle.d19 = Convert.ToBoolean(obj[41].ToString());
            }
            if (obj[42].GetType() != typeof(System.DBNull))
            {
                entDetalle.d20 = Convert.ToBoolean(obj[42].ToString());
            }

            if (obj[43].GetType() != typeof(System.DBNull))
            {
                entDetalle.d21 = Convert.ToBoolean(obj[43].ToString());
            }
            if (obj[44].GetType() != typeof(System.DBNull))
            {
                entDetalle.d22 = Convert.ToBoolean(obj[44].ToString());
            }
            if (obj[45].GetType() != typeof(System.DBNull))
            {
                entDetalle.d23 = Convert.ToBoolean(obj[45].ToString());
            }
            if (obj[46].GetType() != typeof(System.DBNull))
            {
                entDetalle.d24 = Convert.ToBoolean(obj[46].ToString());
            }
            if (obj[47].GetType() != typeof(System.DBNull))
            {
                entDetalle.d25 = Convert.ToBoolean(obj[47].ToString());
            }
            if (obj[48].GetType() != typeof(System.DBNull))
            {
                entDetalle.d26 = Convert.ToBoolean(obj[48].ToString());
            }
            if (obj[49].GetType() != typeof(System.DBNull))
            {
                entDetalle.d27 = Convert.ToBoolean(obj[49].ToString());
            }
            if (obj[50].GetType() != typeof(System.DBNull))
            {
                entDetalle.d28 = Convert.ToBoolean(obj[50].ToString());
            }
            if (obj[51].GetType() != typeof(System.DBNull))
            {
                entDetalle.d29 = Convert.ToBoolean(obj[51].ToString());
            }
            if (obj[52].GetType() != typeof(System.DBNull))
            {
                entDetalle.d30 = Convert.ToBoolean(obj[52].ToString());
            }
            if (obj[53].GetType() != typeof(System.DBNull))
            {
                entDetalle.d31 = Convert.ToBoolean(obj[53].ToString());
            }

            if (obj[54].GetType() != typeof(System.DBNull))
            {
                entDetalle.id_estado = Convert.ToInt32(obj[54].ToString());
            }
            return entDetalle;


        }


        public String insertDetalleRendicion(prod_detalle_rendicion entdetRendicion)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("prod_inserorupdate_rendicion", cnn);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter param;

                param = new SqlParameter("@id_viaje", SqlDbType.Int);
                param.SourceColumn = "id_viaje";
                command.Parameters.Add(param);
                command.Parameters[0].Value = entdetRendicion.id_viaje;

                param = new SqlParameter("@id_detalle", SqlDbType.Int);
                param.SourceColumn = "@id_detalle";
                command.Parameters.Add(param);
                command.Parameters[1].Value = entdetRendicion.id_detalle;


                param = new SqlParameter("@id_tipo_rendicion", SqlDbType.Int);
                param.SourceColumn = "id_tipo_rendicion";
                command.Parameters.Add(param);
                command.Parameters[2].Value = entdetRendicion.id_tipo_rendicion;

                
                param = new SqlParameter("@descripcion", SqlDbType.VarChar);
                param.SourceColumn = "descripcion";
                command.Parameters.Add(param);
                command.Parameters[3].Value = entdetRendicion.descripcion;

                param = new SqlParameter("@debe", SqlDbType.Float);
                param.SourceColumn = "debe";
                command.Parameters.Add(param);
                command.Parameters[4].Value = entdetRendicion.debe;


                param = new SqlParameter("@haber", SqlDbType.Float);
                param.SourceColumn = "haber";
                command.Parameters.Add(param);
                command.Parameters[5].Value = entdetRendicion.haber;
                
                command.ExecuteNonQuery();

                return command.Parameters["@id_detalle"].Value.ToString();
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


        public void EliminarRendicion(string idViaje, string idDetalle)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {
                cnn.Open();
                SqlCommand command = new SqlCommand("prod_delete_rendicion", cnn);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter param;

                param = new SqlParameter("@id_viaje", SqlDbType.Int);
                param.SourceColumn = "id_viaje";
                command.Parameters.Add(param);
                command.Parameters[0].Value = idViaje;

                param = new SqlParameter("@id_detalle", SqlDbType.Int);
                param.SourceColumn = "id_detalle";
                command.Parameters.Add(param);
                command.Parameters[1].Value = idDetalle;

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

    }
}
