

namespace Datos
{
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;
    using Entidades;
    using System.Collections.Generic;
    public class bod_ingresoDetalleDA
    {

        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;



        public void Crear(bod_IngresoDetalle det)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_crearIngresoDetalle", cnn);
                command.CommandType = CommandType.StoredProcedure;


                SqlParameter param;

                param = new SqlParameter("@idProducto", SqlDbType.Int);
                param.SourceColumn = "idProducto";
                command.Parameters.Add(param);
                command.Parameters[0].Value = det.idProducto;

                param = new SqlParameter("@idIngreso", SqlDbType.Int);
                param.SourceColumn = "idIngreso";
                command.Parameters.Add(param);
                command.Parameters[1].Value = det.idIngreso;
                param = new SqlParameter("@idOC", SqlDbType.Int);
                param.SourceColumn = "idOC";
                command.Parameters.Add(param);
                command.Parameters[2].Value = det.idOC;
                param = new SqlParameter("@precioNeto", SqlDbType.Decimal);
                param.SourceColumn = "precioNeto";
                command.Parameters.Add(param);
                command.Parameters[3].Value = det.precioNeto;
                param = new SqlParameter("@cantidadRecepcionada", SqlDbType.Int);
                param.SourceColumn = "cantidadRecepcionada";
                command.Parameters.Add(param);
                command.Parameters[4].Value = det.cantidadRecepcionada;
                param = new SqlParameter("@Total", SqlDbType.Decimal);
                param.SourceColumn = "Total";
                command.Parameters.Add(param);
                command.Parameters[5].Value = det.Total;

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



        public bod_IngresoDetalle BuscarById(int id)
        {
            bod_IngresoDetalle entIngresoDetalle = new bod_IngresoDetalle();


            SqlConnection cnn;
            cnn = new SqlConnection(cadenaConexion);
            cnn.Open();

            SqlCommand command = new SqlCommand("Bod_BuscarDetalleIngresobyiD", cnn);
            command.CommandType = CommandType.StoredProcedure;


            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int, 50, "Id"));
            command.Parameters[0].Value = id;


            DbDataReader reader = (DbDataReader)command.ExecuteReader();

            try
            {
                // check if reader hase any value then return true otherwise return false
                while (reader.Read())
                {
                    object[] obj = new object[reader.FieldCount];

                    reader.GetValues(obj);

                    entIngresoDetalle = ReadEntityTraeListadoDetalleIngreso(obj);



                } return entIngresoDetalle;


            }
#pragma warning disable CS0168 // La variable 'error' se ha declarado pero nunca se usa
            catch (Exception error)
#pragma warning restore CS0168 // La variable 'error' se ha declarado pero nunca se usa
            {
                //cnn.Close();

                //reader.Dispose();
                return entIngresoDetalle;
            }
            finally
            {
                cnn.Close();

                //reader.Dispose();
            }


        }

        private bod_IngresoDetalle ReadEntityTraeListadoDetalleIngreso(object[] obj)
        {
            bod_IngresoDetalle oTbl_IngresoDetalle = new bod_IngresoDetalle();
            if (obj[0].GetType() != typeof(System.DBNull))
            {
                oTbl_IngresoDetalle.Id = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(System.DBNull))
            {
                oTbl_IngresoDetalle.idProducto = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(System.DBNull))
            {
                oTbl_IngresoDetalle.idIngreso = Convert.ToInt32(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(System.DBNull))
            {
                oTbl_IngresoDetalle.idOC = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(System.DBNull))
            {
                oTbl_IngresoDetalle.precioNeto = Convert.ToDecimal(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(System.DBNull))
            {
                oTbl_IngresoDetalle.cantidadRecepcionada = Convert.ToInt32(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(System.DBNull))
            {
                oTbl_IngresoDetalle.Total = Convert.ToDecimal(obj[6].ToString());
            }


            return oTbl_IngresoDetalle;

        }

        public System.Collections.Generic.IList<bod_IngresoDetalle> getListaDetalle(int idIngreso)
        {
            List<bod_IngresoDetalle> entDetalleSolicitudes = new List<bod_IngresoDetalle>();
            bod_IngresoDetalle retorno = new bod_IngresoDetalle();

            SqlConnection cnn;

            cnn = new SqlConnection(cadenaConexion);
            //
            cnn.Open();

            SqlCommand command = new SqlCommand("Bod_ObtenerListaDetalleIngreso", cnn);
            command.CommandType = CommandType.StoredProcedure;


            command.Parameters.Add(new SqlParameter("@idIngreso", SqlDbType.Int, 50, "idIngreso"));
            command.Parameters[0].Value = idIngreso;

            DbDataReader reader = (DbDataReader)command.ExecuteReader();

            try
            {
                // check if reader hase any value then return true otherwise return false
                while (reader.Read())
                {
                    object[] obj = new object[reader.FieldCount];

                    reader.GetValues(obj);

                    retorno = ReadEntityTraeListadoDetalleIngreso(obj);

                    entDetalleSolicitudes.Add(retorno);


                } return entDetalleSolicitudes;

            }
            catch (Exception error)
            {

                 throw error;

            }

            finally
            {
                cnn.Close();

                //reader.Dispose();
            }

        }

        public bod_IngresoDetalle BuscarByIds(int idingreso, int idoc, int idproducto)
        {
            bod_IngresoDetalle entIngresoDetalle = new bod_IngresoDetalle();


            SqlConnection cnn;
            cnn = new SqlConnection(cadenaConexion);
            cnn.Open();

            SqlCommand command = new SqlCommand("Bod_BuscarDetalleIngreso", cnn);
            command.CommandType = CommandType.StoredProcedure;


            command.Parameters.Add(new SqlParameter("@idingreso", SqlDbType.Int, 50, "idingreso"));
            command.Parameters[0].Value = idingreso;
            command.Parameters.Add(new SqlParameter("@idoc", SqlDbType.Int, 50, "idoc"));
            command.Parameters[1].Value = idoc;
            command.Parameters.Add(new SqlParameter("@idproducto", SqlDbType.Int, 50, "idproducto"));
            command.Parameters[2].Value = idproducto;

            DbDataReader reader = (DbDataReader)command.ExecuteReader();

            try
            {
                // check if reader hase any value then return true otherwise return false
                while (reader.Read())
                {
                    object[] obj = new object[reader.FieldCount];

                    reader.GetValues(obj);

                    entIngresoDetalle = ReadEntityTraeListadoDetalleIngreso(obj);



                } return entIngresoDetalle;


            }
            catch (Exception error)
            {
                 throw error;
            }
            finally
            {
                cnn.Close();

                //reader.Dispose();
            }


        }

        public void Borrar(int id)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_EliminarDetalleIngreso", cnn);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter param;

                param = new SqlParameter("@Id", SqlDbType.Int);
                param.SourceColumn = "Id";
                command.Parameters.Add(param);
                command.Parameters[0].Value = id;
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
        }

        public void Actualizar(bod_IngresoDetalle det)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_actualizarDetalleIngreso", cnn);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter param;

                param = new SqlParameter("@Id", SqlDbType.Int);
                param.SourceColumn = "Id";
                command.Parameters.Add(param);
                command.Parameters[0].Value = det.Id;

                param = new SqlParameter("@idProducto", SqlDbType.Int);
                param.SourceColumn = "idProducto";
                command.Parameters.Add(param);
                command.Parameters[1].Value = det.idProducto;
                param = new SqlParameter("@idIngreso", SqlDbType.Int);
                param.SourceColumn = "idIngreso";
                command.Parameters.Add(param);
                command.Parameters[2].Value = det.idIngreso;
                param = new SqlParameter("@idOC", SqlDbType.Int);
                param.SourceColumn = "idOC";
                command.Parameters.Add(param);
                command.Parameters[3].Value = det.idOC;
                param = new SqlParameter("@precioNeto", SqlDbType.Decimal);
                param.SourceColumn = "precioNeto";
                command.Parameters.Add(param);
                command.Parameters[4].Value = det.precioNeto;
                param = new SqlParameter("@cantidadRecepcionada", SqlDbType.Int);
                param.SourceColumn = "cantidadRecepcionada";
                command.Parameters.Add(param);
                command.Parameters[5].Value = det.cantidadRecepcionada;
                param = new SqlParameter("@Total", SqlDbType.Decimal);
                param.SourceColumn = "Total";
                command.Parameters.Add(param);
                command.Parameters[6].Value = det.Total;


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

        public bool ExisteProductoenINGDetByOC(int Ingreso, int idOC, int idProducto)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_ExisteProductoenINGDetByOC", cnn);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter param;

                param = new SqlParameter("@idIngreso", SqlDbType.Int);
                param.SourceColumn = "idIngreso";
                command.Parameters.Add(param);
                command.Parameters[0].Value = Ingreso;

                param = new SqlParameter("@idOC", SqlDbType.Int);
                param.SourceColumn = "idOC";
                command.Parameters.Add(param);
                command.Parameters[1].Value = idOC;
                param = new SqlParameter("@idProducto", SqlDbType.Int);
                param.SourceColumn = "idProducto";
                command.Parameters.Add(param);
                command.Parameters[2].Value = idProducto;


                int retorno = (Convert.ToInt32(command.ExecuteScalar()));

                if (retorno > 0)
                    return true;
                else
                    return false;

            }
#pragma warning disable CS0168 // La variable 'error' se ha declarado pero nunca se usa
            catch (Exception error)
#pragma warning restore CS0168 // La variable 'error' se ha declarado pero nunca se usa
            {

                //cnn.Close();
                return true;
            }
            finally
            {
                cnn.Close();

            }


        }
    }
}