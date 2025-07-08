

namespace Datos
{
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;
    using Entidades;
    public class bod_AjusteIngresoDA
    {

        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public void ActualizarAjuste(int Cantidad, int idingreso)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_actualizarIngresoAjuste", cnn);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter param;

                param = new SqlParameter("@idingreso", SqlDbType.Int);
                param.SourceColumn = "idingreso";
                command.Parameters.Add(param);
                command.Parameters[0].Value = idingreso;
                param = new SqlParameter("@cantidadRecepcionada", SqlDbType.Int);
                param.SourceColumn = "cantidadRecepcionada";
                command.Parameters.Add(param);
                command.Parameters[1].Value = Cantidad;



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

        public void BorrarAjuste(int idajuste)
        {
            {
                SqlConnection cnn = new SqlConnection(cadenaConexion);

                try
                {

                    cnn.Open();
                    SqlCommand command = new SqlCommand("Bod_BorrarIngresoAjuste", cnn);
                    command.CommandType = CommandType.StoredProcedure;

                    SqlParameter param;

                    param = new SqlParameter("@idingreso", SqlDbType.Int);
                    param.SourceColumn = "idingreso";
                    command.Parameters.Add(param);
                    command.Parameters[0].Value = idajuste;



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
        }

        public void Aprobar(string aprobo, string idingreso)
        {
     
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_AjustedeIngresos", cnn);
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter param;
                param = new SqlParameter("@idingreso", SqlDbType.VarChar);
                param.Size = 50;
                param.SourceColumn = "idingreso";
                command.Parameters.Add(param);
                command.Parameters[0].Value = idingreso;
                param = new SqlParameter("@aprobo", SqlDbType.VarChar);
                param.Size = 200;
                param.SourceColumn = "aprobo";
                command.Parameters.Add(param);
                command.Parameters[1].Value = aprobo;
                command.ExecuteNonQuery();
                 
            }
            catch (Exception error )
            {
                throw error;
            }
            finally
            {
                cnn.Close();
            }

        }
         
            public void CrearAjuste(bod_AjusteIngreso ingreso)
        { 
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_CreaNuevoIngresoAjuste", cnn);
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter param;
                param = new SqlParameter("@idIngreso", SqlDbType.Int);
                 param.Size = 50;
                 param.SourceColumn = "idIngreso";
                command.Parameters.Add(param);
                command.Parameters[0].Value = ingreso.idIngreso;
                param = new SqlParameter("@idProducto", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idProducto";
                command.Parameters.Add(param);
                command.Parameters[1].Value = ingreso.idProducto;

                param = new SqlParameter("@cantidadRecepcionada", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "cantidadRecepcionada";
                command.Parameters.Add(param);
                command.Parameters[2].Value = ingreso.cantidadRecepcionada;

                param = new SqlParameter("@estado", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "estado";
                command.Parameters.Add(param);
                command.Parameters[3].Value = ingreso.estado;


                param = new SqlParameter("@Neto", SqlDbType.Decimal);
                param.Size = 50;
                param.SourceColumn = "Neto";
                command.Parameters.Add(param);
                command.Parameters[4].Value = ingreso.precioNeto;

                param = new SqlParameter("@Total", SqlDbType.Decimal);
                param.Size = 50;
                param.SourceColumn = "Total";
                command.Parameters.Add(param);
                command.Parameters[5].Value = ingreso.Total;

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