

namespace Datos
{
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;
    using Entidades;
    public class bod_detalleOrdenCompraDA
    {

        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;
        bod_detalleOrdenCompra entDetalle = new bod_detalleOrdenCompra();
        public bod_detalleOrdenCompra BuscarbyidProductoidOC(int idProducto, int idOC)
        {
            entDetalle = new bod_detalleOrdenCompra();
            SqlConnection cnn;
            cnn = new SqlConnection(cadenaConexion);
            cnn.Open();
            SqlCommand command = new SqlCommand("Bod_BuscarDetalleOCByProdOC", cnn);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(new SqlParameter("@idproducto", SqlDbType.Int, 50, "idproducto"));
            command.Parameters[0].Value = idProducto;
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

                    entDetalle = ReadEntityDetalleOrdenCompra(obj);
                     
                } return entDetalle;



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
        public bod_detalleOrdenCompra BuscarbyID(int idOCDet)
        {
            entDetalle = new bod_detalleOrdenCompra();
            SqlConnection cnn;
            cnn = new SqlConnection(cadenaConexion);
            cnn.Open();
            SqlCommand command = new SqlCommand("Bod_BuscarDetalleOrdenCompra", cnn);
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

                    entDetalle = ReadEntityDetalleOrdenCompra(obj);



                } return entDetalle;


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
        public void insupdateDetOrdenCompra(bod_detalleOrdenCompra entDetOrdenCompra)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);
            cnn.Open();
            try
            { 
                SqlCommand command = new SqlCommand("Bod_insupdateDetOrdenCompra", cnn);
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter param;
                param = new SqlParameter("@idProducto", SqlDbType.Int);
                param.SourceColumn = "idProducto";
                command.Parameters.Add(param);
                command.Parameters[0].Value = entDetOrdenCompra.idProducto;
                param = new SqlParameter("@idOC", SqlDbType.Int);
                param.SourceColumn = "idOC";
                command.Parameters.Add(param);
                command.Parameters[1].Value = entDetOrdenCompra.idOC;
                param = new SqlParameter("@idSolicitud", SqlDbType.Int);
                param.SourceColumn = "idSolicitud";
                command.Parameters.Add(param);
                command.Parameters[2].Value = entDetOrdenCompra.idSolicitud;
                param = new SqlParameter("@preciounitario", SqlDbType.Decimal);
                param.SourceColumn = "preciounitario";
                command.Parameters.Add(param);
                command.Parameters[3].Value = entDetOrdenCompra.preciounitario;
                param = new SqlParameter("@precioneto", SqlDbType.Decimal);
                param.SourceColumn = "precioneto";
                command.Parameters.Add(param);
                command.Parameters[4].Value = entDetOrdenCompra.precioneto;
                param = new SqlParameter("@descuento", SqlDbType.Decimal);
                param.SourceColumn = "descuento";
                command.Parameters.Add(param);
                command.Parameters[5].Value = entDetOrdenCompra.descuento;
                param = new SqlParameter("@iva", SqlDbType.Decimal);
                param.SourceColumn = "iva";
                command.Parameters.Add(param);
                command.Parameters[6].Value = entDetOrdenCompra.iva;
                param = new SqlParameter("@total", SqlDbType.Decimal);
                param.SourceColumn = "total";
                command.Parameters.Add(param);
                command.Parameters[7].Value = entDetOrdenCompra.Subtotal;
                param = new SqlParameter("@estado", SqlDbType.Bit);
                param.SourceColumn = "estado";
                command.Parameters.Add(param);
                command.Parameters[8].Value = entDetOrdenCompra.estado;
                param = new SqlParameter("@editar", SqlDbType.Bit);
                param.SourceColumn = "editar";
                command.Parameters.Add(param);
                command.Parameters[9].Value = entDetOrdenCompra.editar;
                param = new SqlParameter("@cantidadSolicitada", SqlDbType.Int);
                param.SourceColumn = "cantidadSolicitada";
                command.Parameters.Add(param);
                command.Parameters[10].Value = entDetOrdenCompra.cantidadSolicitada;
                param = new SqlParameter("@candidadRecepcionada", SqlDbType.Int);
                param.SourceColumn = "candidadRecepcionada";
                command.Parameters.Add(param);
                command.Parameters[11].Value = entDetOrdenCompra.candidadRecepcionada;
                param = new SqlParameter("@id", SqlDbType.Int);
                param.SourceColumn = "@id";
                command.Parameters.Add(param);
                command.Parameters[12].Value = entDetOrdenCompra.Id;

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
        private bod_detalleOrdenCompra ReadEntityDetalleOrdenCompra(object[] obj)
        {
            entDetalle = new bod_detalleOrdenCompra();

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
                entDetalle.Subtotal = Convert.ToDecimal(obj[8].ToString());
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
        public void Borrar(bod_detalleOrdenCompra entDetOrdenCompra)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);
            cnn.Open();
            try
            {


                SqlCommand command = new SqlCommand("Bod_EliminarDetalleOrdenCompra", cnn);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter param;

                param = new SqlParameter("@Id", SqlDbType.Int);
                param.SourceColumn = "Id";
                command.Parameters.Add(param);
                command.Parameters[0].Value = entDetOrdenCompra.Id;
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
         public DataTable BuscarpdfbyidProductoidOC(int IdOrdenCompra, int imprimir)
        {
            // Busca en la tabla los datos indicados en el parámetro
            // el parámetro contendrá lo que se usará después del WHERE
            SqlDataAdapter da;
            DataTable dt = new DataTable("Tbl_DetalleOrdenCompra");
            string sel = "";
            if (imprimir == 0)
                sel = "SELECT Tbl_DetalleOrdenCompra.cantidadSolicitada as 'Cantidad', Tbl_Producto.codigo, Tbl_Producto.descripcion,isnull(ubicacion,'') 'Ubicación' ,  Tbl_DetalleOrdenCompra.preciounitario as 'precio unitario', Tbl_DetalleOrdenCompra.total FROM     Tbl_DetalleOrdenCompra INNER JOIN Tbl_Producto ON Tbl_DetalleOrdenCompra.idProducto = Tbl_Producto.idProducto where idoc ='" + IdOrdenCompra + "'";
            else
                sel = "SELECT (Tbl_DetalleOrdenCompra.cantidadSolicitada -Tbl_DetalleOrdenCompra.candidadRecepcionada) as 'Cantidad', Tbl_Producto.codigo, Tbl_Producto.descripcion,isnull(ubicacion,'') 'Ubicación', Tbl_DetalleOrdenCompra.preciounitario as 'precio unitario', Tbl_DetalleOrdenCompra.total FROM     Tbl_DetalleOrdenCompra INNER JOIN Tbl_Producto ON Tbl_DetalleOrdenCompra.idProducto = Tbl_Producto.idProducto where   candidadRecepcionada <> cantidadSolicitada and idoc ='" + IdOrdenCompra + "'";

            //
            da = new SqlDataAdapter(sel, cadenaConexion);
            da.Fill(dt);

            return dt;
        }
    }
}