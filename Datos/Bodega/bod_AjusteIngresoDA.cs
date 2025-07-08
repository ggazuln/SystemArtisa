namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.SqlClient;

    public class bod_AjusteIngresoDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public void ActualizarAjuste(int Cantidad, int idingreso)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_actualizarIngresoAjuste", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idingreso", SqlDbType.Int)
                {
                    SourceColumn = "idingreso"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = idingreso;
                parameter = new SqlParameter("@cantidadRecepcionada", SqlDbType.Int)
                {
                    SourceColumn = "cantidadRecepcionada"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = Cantidad;
                command2.ExecuteNonQuery();
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
        }

        public void Aprobar(string aprobo, string idingreso)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_AjustedeIngresos", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idingreso", SqlDbType.VarChar)
                {
                    Size = 50,
                    SourceColumn = "idingreso"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = idingreso;
                parameter = new SqlParameter("@aprobo", SqlDbType.VarChar)
                {
                    Size = 200,
                    SourceColumn = "aprobo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = aprobo;
                command2.ExecuteNonQuery();
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
        }

        public void BorrarAjuste(int idajuste)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_BorrarIngresoAjuste", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idingreso", SqlDbType.Int)
                {
                    SourceColumn = "idingreso"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = idajuste;
                command1.ExecuteNonQuery();
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
        }

        public void CrearAjuste(bod_AjusteIngreso ingreso)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_CreaNuevoIngresoAjuste", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idIngreso", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idIngreso"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = ingreso.idIngreso;
                parameter = new SqlParameter("@idProducto", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idProducto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = ingreso.idProducto;
                parameter = new SqlParameter("@cantidadRecepcionada", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "cantidadRecepcionada"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = ingreso.cantidadRecepcionada;
                parameter = new SqlParameter("@estado", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = ingreso.estado;
                parameter = new SqlParameter("@Neto", SqlDbType.Decimal)
                {
                    Size = 50,
                    SourceColumn = "Neto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = ingreso.precioNeto;
                parameter = new SqlParameter("@Total", SqlDbType.Decimal)
                {
                    Size = 50,
                    SourceColumn = "Total"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = ingreso.Total;
                command2.ExecuteNonQuery();
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
        }
    }
}

