

namespace Datos
{
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;
    using Entidades;
    public class bod_ordenMovDA
    {

        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;
        

        public void ActualizarOrdenMovimiento(int p)
        {

            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_actualizarOrdenMovimiento", cnn);
                command.CommandType = CommandType.StoredProcedure;



                SqlParameter param;

                param = new SqlParameter("@idOrden_Compra", SqlDbType.Int);
                param.SourceColumn = "idOrden_Compra";
                command.Parameters.Add(param);
                command.Parameters[0].Value = p;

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
        public void ActualizarOrdenCompra(int p)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_actualizarOrdenMovimiento", cnn);
                command.CommandType = CommandType.StoredProcedure;



                SqlParameter param;

                param = new SqlParameter("@idOrden_Compra", SqlDbType.Int);
                param.SourceColumn = "idOrden_Compra";
                command.Parameters.Add(param);
                command.Parameters[0].Value = p;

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
        public bod_OdenMov BuscarbynumSolicitud(string tipo,string numSolicitud)
        {
            bod_OdenMov entOrdenMovi = new bod_OdenMov();


            SqlConnection cnn;
            cnn = new SqlConnection(cadenaConexion);
            cnn.Open();

            SqlCommand command = new SqlCommand("Bod_BuscarOrdenMovimientobyNum", cnn);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(new SqlParameter("@numsolicitud", SqlDbType.Int, 50, "@numsolicitud"));
            command.Parameters[0].Value = numSolicitud;
            command.Parameters.Add(new SqlParameter("@tipoDoc", SqlDbType.Int, 50, "@tipoDoc"));
            command.Parameters[1].Value = tipo;
            DbDataReader reader = (DbDataReader)command.ExecuteReader();

            try
            {
                // check if reader hase any value then return true otherwise return false
                while (reader.Read())
                {
                    object[] obj = new object[reader.FieldCount];
                    reader.GetValues(obj);
                    entOrdenMovi = ReadentOrdenMovimiento(obj);

                }

                return entOrdenMovi;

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
        public bod_OdenMov BuscarbyId(string idOrdenMov)
        {
            bod_OdenMov entOrdenMovi = new bod_OdenMov();


            SqlConnection cnn;
            cnn = new SqlConnection(cadenaConexion);
            cnn.Open();

            SqlCommand command = new SqlCommand("Bod_BuscarOrdenMovimiento", cnn);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(new SqlParameter("@idOC", SqlDbType.Int, 50, "@idOC"));
            command.Parameters[0].Value =  idOrdenMov;
            DbDataReader reader = (DbDataReader)command.ExecuteReader();

            try
            {
                // check if reader hase any value then return true otherwise return false
                while (reader.Read())
                {
                    object[] obj = new object[reader.FieldCount];
                    reader.GetValues(obj);
                    entOrdenMovi = ReadentOrdenMovimiento(obj);

                }

                return entOrdenMovi;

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
        private bod_OdenMov ReadentOrdenMovimiento(object[] obj)
        {
            bod_OdenMov entOrdenMov = new bod_OdenMov();
 
            if (obj[0].GetType() != typeof(System.DBNull))
            {
                entOrdenMov.idOrdenMovimiento = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(System.DBNull))
            {
                entOrdenMov.descripcion = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(System.DBNull))
            {
                entOrdenMov.descuento= Convert.ToDecimal(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(System.DBNull))
            {
                entOrdenMov.estado = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(System.DBNull))
            {
                entOrdenMov.estadodes = obj[4].ToString();
            } 
            if (obj[5].GetType() != typeof(System.DBNull))
            {
                entOrdenMov.fechaEmision = obj[5].ToString();
            }
            if (obj[6].GetType() != typeof(System.DBNull))
            {
                entOrdenMov.idbodega = Convert.ToInt32( obj[6].ToString());
            }
            
            if (obj[7].GetType() != typeof(System.DBNull))
            {
                entOrdenMov.idUsuario = Convert.ToInt32(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(System.DBNull))
            {
                entOrdenMov.iva = Convert.ToDecimal(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(System.DBNull))
            {
                entOrdenMov.neto = Convert.ToDecimal(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(System.DBNull))
            {
                entOrdenMov.numFactura = obj[10].ToString();
            }
            if (obj[11].GetType() != typeof(System.DBNull))
            {
                entOrdenMov.numSolicitud = obj[11].ToString();
            }
            if (obj[12].GetType() != typeof(System.DBNull))
            {
                entOrdenMov.porcentajedescuento=Convert.ToDecimal( obj[12].ToString());
            }
            if (obj[13].GetType() != typeof(System.DBNull))
            {
                entOrdenMov.idProveedor = Convert.ToInt32( obj[13].ToString());
            }
            if (obj[14].GetType() != typeof(System.DBNull))
            {
                entOrdenMov.subtotal = Convert.ToDecimal( obj[14].ToString());
            }
            if (obj[15].GetType() != typeof(System.DBNull))
            {
                entOrdenMov.total = Convert.ToDecimal(obj[15].ToString());
            }
            if (obj[16].GetType() != typeof(System.DBNull))
            {
                entOrdenMov.tipoOrdenMovimiento = Convert.ToInt32(obj[16].ToString());
            }
            if (obj[17].GetType() != typeof(System.DBNull))
            {
                entOrdenMov.usuario=  obj[17].ToString();
            } 
            return entOrdenMov;
        }
        public void Actualizar(bod_OdenMov entOrdenMov)
        {
            throw new NotImplementedException();
        }
        public int insUpdOrdenMov(bod_OdenMov entOrdenCompra)
        {
             
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                 
                SqlCommand command = new SqlCommand("Bod_insertUpdateOM", cnn); //28/01/2016 se agrega estado enviado a OC solicitud
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter param;
                param = new SqlParameter("@idOrden_Compra", SqlDbType.Int);
                param.SourceColumn = "idOrden_Compra";
                command.Parameters.Add(param);
                command.Parameters[0].Direction = ParameterDirection.Output;
                command.Parameters[0].Value = 0;
                param = new SqlParameter("@numSolicitud", SqlDbType.VarChar);
                param.Size = 50;
                param.SourceColumn = "numSolicitud";
                command.Parameters.Add(param);
                command.Parameters[1].Value = entOrdenCompra.numSolicitud;
                param = new SqlParameter("@fechaEmision", SqlDbType.VarChar);
                param.Size = 13;
                param.SourceColumn = "fechaEmision";
                command.Parameters.Add(param);
                command.Parameters[2].Value = entOrdenCompra.fechaEmision;
                param = new SqlParameter("@tipoOrden", SqlDbType.Int);
                param.SourceColumn = "tipoOrden";
                command.Parameters.Add(param);
                command.Parameters[3].Value = entOrdenCompra.tipoOrdenMovimiento;
                param = new SqlParameter("@descripcion", SqlDbType.VarChar);
                param.Size = 150;
                param.SourceColumn = "descripcion";
                command.Parameters.Add(param);
                command.Parameters[4].Value = entOrdenCompra.descripcion;
                param = new SqlParameter("@idUsuario", SqlDbType.Int);
                param.SourceColumn = "idUsuario";
                command.Parameters.Add(param);
                command.Parameters[5].Value = entOrdenCompra.idUsuario;
                param = new SqlParameter("@estado", SqlDbType.Int);
                param.SourceColumn = "estado";
                command.Parameters.Add(param);
                command.Parameters[6].Value = entOrdenCompra.estado;
                param = new SqlParameter("@idProveedor", SqlDbType.Int);
                param.SourceColumn = "idProveedor";
                command.Parameters.Add(param);
                command.Parameters[7].Value = entOrdenCompra.idProveedor;
                param = new SqlParameter("@idbodega", SqlDbType.Int);
                param.SourceColumn = "idbodega";
                command.Parameters.Add(param);
                command.Parameters[8].Value = entOrdenCompra.idbodega;
                // Nuevo para cuando es editar
                param = new SqlParameter("@idOC", SqlDbType.Int);
                param.SourceColumn = "idOC";
                command.Parameters.Add(param);
                command.Parameters[9].Value = entOrdenCompra.idOrdenMovimiento;
                param = new SqlParameter("@neto", SqlDbType.Decimal);
                param.SourceColumn = "neto";
                command.Parameters.Add(param);
                command.Parameters[10].Value = entOrdenCompra.neto;
                param = new SqlParameter("@descuento", SqlDbType.Decimal);
                param.SourceColumn = "descuento";
                command.Parameters.Add(param);
                command.Parameters[11].Value = entOrdenCompra.descuento;
                param = new SqlParameter("@porcentajedescuento", SqlDbType.Decimal);
                param.SourceColumn = "porcentajedescuento";
                command.Parameters.Add(param);
                command.Parameters[12].Value = entOrdenCompra.porcentajedescuento;
                param = new SqlParameter("@subtotal", SqlDbType.Decimal);
                param.SourceColumn = "subtotal";
                command.Parameters.Add(param);
                command.Parameters[13].Value = entOrdenCompra.idbodega;
                param = new SqlParameter("@iva", SqlDbType.Decimal);
                param.SourceColumn = "iva";
                command.Parameters.Add(param);
                command.Parameters[14].Value = entOrdenCompra.iva;
                param = new SqlParameter("@total", SqlDbType.Decimal);
                param.SourceColumn = "total";
                command.Parameters.Add(param);
                command.Parameters[15].Value = entOrdenCompra.total;
                command.ExecuteNonQuery();
                return Convert.ToInt32(command.Parameters["@idOrden_Compra"].Value);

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
        public int Creara(int numsolicitud, int numsalida)
        { 

            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_CreaOM", cnn);
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter param;
                param = new SqlParameter("@idOrdenMovimiento", SqlDbType.Int);
                param.SourceColumn = "idOrdenMovimiento";
                command.Parameters.Add(param);
                command.Parameters[0].Direction = ParameterDirection.Output;
                command.Parameters[0].Value = 0;
                param = new SqlParameter("@numsolicitud", SqlDbType.Int);
                param.SourceColumn = "numsolicitud";
                command.Parameters.Add(param);
                command.Parameters[1].Value = numsolicitud;
                param = new SqlParameter("@idsalida", SqlDbType.Int);
                param.SourceColumn = "idsalida";
                command.Parameters.Add(param);
                command.Parameters[2].Value = numsalida;
                command.ExecuteNonQuery();
                int idOrden = Convert.ToInt32(command.Parameters["@idOrdenMovimiento"].Value);
                return idOrden;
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