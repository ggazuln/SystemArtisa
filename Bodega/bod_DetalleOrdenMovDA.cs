

namespace Datos
{
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;
    using Entidades;
    public class bod_DetalleOrdenMovDA
    {

        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;


        public bod_detalleOrdenMov BuscarbyId(int idOCDet)
        {

            bod_detalleOrdenMov entDetalleOrdenMovimiento = new bod_detalleOrdenMov();


            SqlConnection cnn;
            cnn = new SqlConnection(cadenaConexion);
            cnn.Open();

            SqlCommand command = new SqlCommand("Bod_BuscarDetalleOrdenMov", cnn);
            command.CommandType = CommandType.StoredProcedure;


            command.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int, 50, "Id"));
            command.Parameters[0].Value = idOCDet;

            DbDataReader reader = (DbDataReader)command.ExecuteReader();

            try
            {
                // check if reader hase any value then return true otherwise return false
                while (reader.Read())
                {
                    object[] obj = new object[reader.FieldCount];

                    reader.GetValues(obj);

                    entDetalleOrdenMovimiento = ReadEntityDetalleOrdenMovimiento(obj);



                } return entDetalleOrdenMovimiento;


            }
#pragma warning disable CS0168 // La variable 'error' se ha declarado pero nunca se usa
            catch (Exception error)
#pragma warning restore CS0168 // La variable 'error' se ha declarado pero nunca se usa
            {
                //cnn.Close();

                //reader.Dispose();
                return entDetalleOrdenMovimiento;
            }
            finally
            {
                cnn.Close();

                //reader.Dispose();
            }
        }

        private static bod_detalleOrdenMov ReadEntityDetalleOrdenMovimiento(object[] obj)
        {
            bod_detalleOrdenMov entDetalle = new bod_detalleOrdenMov();

            if (obj[0].GetType() != typeof(System.DBNull))
            {
                entDetalle.Id = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(System.DBNull))
            {
                entDetalle.idProducto = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(System.DBNull))
            {
                entDetalle.idOC = Convert.ToInt32(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(System.DBNull))
            {
                entDetalle.idSolicitud = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(System.DBNull))
            {
                entDetalle.preciounitario = Convert.ToDecimal(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(System.DBNull))
            {
                entDetalle.precioneto = Convert.ToDecimal(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(System.DBNull))
            {
                entDetalle.descuento = Convert.ToDecimal(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(System.DBNull))
            {
                entDetalle.iva = Convert.ToDecimal(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(System.DBNull))
            {
                entDetalle.total = Convert.ToDecimal(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(System.DBNull))
            {
                entDetalle.estado = Convert.ToBoolean(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(System.DBNull))
            {
                entDetalle.editar = Convert.ToBoolean(obj[10].ToString());
            }
            if (obj[11].GetType() != typeof(System.DBNull))
            {
                entDetalle.cantidadSolicitada = Convert.ToInt32(obj[11].ToString());
            }
            if (obj[12].GetType() != typeof(System.DBNull))
            {
                entDetalle.candidadRecepcionada = Convert.ToInt32(obj[12].ToString());
            }
            return entDetalle;

        }

        public bod_detalleOrdenMov BuscarbyidProductoidOC(int idproducto, int idOC)
        {

            bod_detalleOrdenMov entDetalleOrdenMov = new bod_detalleOrdenMov();
            entDetalleOrdenMov = null;

            SqlConnection cnn;
            cnn = new SqlConnection(cadenaConexion);
            cnn.Open();

            SqlCommand command = new SqlCommand("Bod_BuscarDetalleMovByProdOC", cnn);
            command.CommandType = CommandType.StoredProcedure;


            command.Parameters.Add(new SqlParameter("@idproducto", SqlDbType.Int, 50, "idproducto"));
            command.Parameters[0].Value = idproducto;
            command.Parameters.Add(new SqlParameter("@idOC", SqlDbType.Int, 50, "idOC"));
            command.Parameters[1].Value = idOC;
            DbDataReader reader = (DbDataReader)command.ExecuteReader();

            try
            {
                // check if reader hase any value then return true otherwise return false
                while (reader.Read())
                {
                    object[] obj = new object[reader.FieldCount];

                    reader.GetValues(obj);

                    entDetalleOrdenMov = ReadEntityDetalleOrdenMovimiento(obj);



                } return entDetalleOrdenMov;


            }
            catch (Exception error)
            {
                throw error;
#pragma warning disable CS0162 // Se ha detectado código inaccesible
                return entDetalleOrdenMov;
#pragma warning restore CS0162 // Se ha detectado código inaccesible

            }
            finally
            {
                cnn.Close();

                //reader.Dispose();
            }
        }

        public void Actualizar(bod_detalleOrdenMov detOC)
        {

            SqlConnection cnn = new SqlConnection(cadenaConexion);
            cnn.Open();
            try
            {


                SqlCommand command = new SqlCommand("Bod_actualizardetalleOrdenMov", cnn);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter param;

                param = new SqlParameter("@cantidadSolicitada", SqlDbType.Int);
                param.SourceColumn = "cantidadSolicitada";
                command.Parameters.Add(param);
                command.Parameters[0].Value = detOC.cantidadSolicitada;
                param = new SqlParameter("@candidadRecepcionada", SqlDbType.Int);
                param.SourceColumn = "candidadRecepcionada";
                command.Parameters.Add(param);
                command.Parameters[1].Value = detOC.candidadRecepcionada;
                param = new SqlParameter("@precioneto", SqlDbType.Decimal, 150);
                param.SourceColumn = "precioneto";
                command.Parameters.Add(param);
                command.Parameters[2].Value = detOC.precioneto;
                param = new SqlParameter("@preciounitario", SqlDbType.Decimal);
                param.SourceColumn = "preciounitario";
                command.Parameters.Add(param);
                command.Parameters[3].Value = detOC.preciounitario;
                param = new SqlParameter("@descuento", SqlDbType.Decimal);
                param.SourceColumn = "descuento";
                command.Parameters.Add(param);
                command.Parameters[4].Value = detOC.descuento;
                param = new SqlParameter("@total", SqlDbType.Decimal);
                param.SourceColumn = "total";
                command.Parameters.Add(param);
                command.Parameters[5].Value = detOC.total;
                param = new SqlParameter("@iva", SqlDbType.Decimal);
                param.SourceColumn = "iva";
                command.Parameters.Add(param);
                command.Parameters[6].Value = detOC.iva;
                param = new SqlParameter("@Id", SqlDbType.Int);
                param.SourceColumn = "Id";
                command.Parameters.Add(param);
                command.Parameters[7].Value = detOC.Id;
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

        public void Crear(bod_detalleOrdenMov det)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            cnn.Open();
            SqlCommand command = new SqlCommand("Bod_crearDetalleOrdenMovimiento", cnn);
            command.CommandType = CommandType.StoredProcedure;

            SqlParameter param;

            try
            {
                param = new SqlParameter("@idProducto", SqlDbType.Int);
                param.SourceColumn = "idProducto";
                command.Parameters.Add(param);
                command.Parameters[0].Value = det.idProducto;
                param = new SqlParameter("@idOC", SqlDbType.Int);
                param.SourceColumn = "idOC";
                command.Parameters.Add(param);
                command.Parameters[1].Value = det.idOC;
                param = new SqlParameter("@idSolicitud", SqlDbType.Int);
                param.SourceColumn = "idSolicitud";
                command.Parameters.Add(param);
                command.Parameters[2].Value = det.idSolicitud;
                param = new SqlParameter("@preciounitario", SqlDbType.Decimal);
                param.SourceColumn = "preciounitario";
                command.Parameters.Add(param);
                command.Parameters[3].Value = det.preciounitario;
                param = new SqlParameter("@precioneto", SqlDbType.Decimal);
                param.SourceColumn = "precioneto";
                command.Parameters.Add(param);
                command.Parameters[4].Value = det.precioneto;
                param = new SqlParameter("@descuento", SqlDbType.Decimal);
                param.SourceColumn = "descuento";
                command.Parameters.Add(param);
                command.Parameters[5].Value = det.descuento;
                param = new SqlParameter("@iva", SqlDbType.Decimal);
                param.SourceColumn = "iva";
                command.Parameters.Add(param);
                command.Parameters[6].Value = det.iva;
                param = new SqlParameter("@total", SqlDbType.Decimal);
                param.SourceColumn = "total";
                command.Parameters.Add(param);
                command.Parameters[7].Value = det.total;
                param = new SqlParameter("@estado", SqlDbType.Bit);
                param.SourceColumn = "estado";
                command.Parameters.Add(param);
                command.Parameters[8].Value = det.estado;
                param = new SqlParameter("@editar", SqlDbType.Bit);
                param.SourceColumn = "editar";
                command.Parameters.Add(param);
                command.Parameters[9].Value = det.editar;
                param = new SqlParameter("@cantidadSolicitada", SqlDbType.Int);
                param.SourceColumn = "cantidadSolicitada";
                command.Parameters.Add(param);
                command.Parameters[10].Value = det.cantidadSolicitada;
                param = new SqlParameter("@candidadRecepcionada", SqlDbType.Int);
                param.SourceColumn = "candidadRecepcionada";
                command.Parameters.Add(param);
                command.Parameters[11].Value = det.candidadRecepcionada;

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

        public string ActualizarMovimiento(int cantidad, decimal valor, int id)
        {
            string mensaje = "Datos Actualizados Correctamente";

            SqlConnection cnn = new SqlConnection(cadenaConexion);

            cnn.Open();
            SqlCommand command = new SqlCommand("Bod_ActualizarMovimiento", cnn);
            command.CommandType = CommandType.StoredProcedure;

            SqlParameter param;

            try
            {
                param = new SqlParameter("@cantidad", SqlDbType.Int);
                param.SourceColumn = "cantidad";
                command.Parameters.Add(param);
                command.Parameters[0].Value = cantidad;
                param = new SqlParameter("@valor", SqlDbType.Decimal);
                param.SourceColumn = "valor";
                command.Parameters.Add(param);
                command.Parameters[1].Value = valor;
                param = new SqlParameter("@id", SqlDbType.Int);
                param.SourceColumn = "id";
                command.Parameters.Add(param);
                command.Parameters[2].Value = id;
                command.ExecuteNonQuery();

            }
            catch (Exception error)
            {

                //cnn.Close();
                return error.Message.ToString();

            }
            finally
            {
                cnn.Close();
                 
            }


            return mensaje;


        }
    }
}
