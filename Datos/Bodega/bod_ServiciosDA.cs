namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class bod_ServiciosDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public bod_Servicios Buscar(int idServicios)
        {
            bod_Servicios servicios2;
            bod_Servicios servicios = new bod_Servicios();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_BuscarServicios", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@idServicios", SqlDbType.Int, 50, "idServicios"));
            command1.Parameters[0].Value = idServicios;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        servicios2 = servicios;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    servicios = ReadEntityServicios(values);
                }
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
                reader.Dispose();
            }
            return servicios2;
        }


        public int BuscarbyOC(int idOc)
        {
            int num;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_BuscarbyOC", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idOC", SqlDbType.Int)
                {
                    SourceColumn = "idOC"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = idOc;
                num = Convert.ToInt32(command1.ExecuteScalar());
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
            return num;
        }

        public void CreaServicios(out int idServicios, bod_Servicios Servicios)
        {
            idServicios = 0;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand("Bod_InsUpdateServicios", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter parameter = new SqlParameter("@idServicios", SqlDbType.Int)
                {
                    SourceColumn = "idServicios"
                };
                command.Parameters.Add(parameter);
                command.Parameters[0].Direction = ParameterDirection.Output;
                command.Parameters[0].Value = 0;
                parameter = new SqlParameter("@idBodega", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idBodega"
                };
                command.Parameters.Add(parameter);
                command.Parameters[1].Value = Servicios.idbodega;
                parameter = new SqlParameter("@idEstado", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idEstado"
                };
                command.Parameters.Add(parameter);
                command.Parameters[2].Value = Servicios.idEstado;
                parameter = new SqlParameter("@idOrdenCompra", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idOrdenCompra"
                };
                command.Parameters.Add(parameter);
                command.Parameters[3].Value = Servicios.idOrdenCompra;
                parameter = new SqlParameter("@Descripcion", SqlDbType.VarChar)
                {
                    Size = 50,
                    SourceColumn = "Descripcion"
                };
                command.Parameters.Add(parameter);
                command.Parameters[4].Value = Servicios.Descripcion;
                parameter = new SqlParameter("@fechaEmision", SqlDbType.DateTime)
                {
                    Size = 50,
                    SourceColumn = "fechaEmision"
                };
                command.Parameters.Add(parameter);
                command.Parameters[5].Value = Servicios.fechaEmision;
                parameter = new SqlParameter("@idDetalleOC", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idDetalleOC"
                };
                command.Parameters.Add(parameter);
                command.Parameters[6].Value = Servicios.idDetalleOC;
                parameter = new SqlParameter("@id_centroCosto", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "id_centroCosto"
                };
                command.Parameters.Add(parameter);
                command.Parameters[7].Value = Servicios.id_centroCosto;
                parameter = new SqlParameter("@UsuarioCreador", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "UsuarioCreador"
                };
                command.Parameters.Add(parameter);
                command.Parameters[8].Value = Servicios.UsuarioCreador;
                parameter = new SqlParameter("@id", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "id"
                };
                command.Parameters.Add(parameter);
                command.Parameters[9].Value = Servicios.idServicio;
                parameter = new SqlParameter("@NroDocumento", SqlDbType.VarChar)
                {
                    Size = 50,
                    SourceColumn = "NroDocumento"
                };
                command.Parameters.Add(parameter);
                command.Parameters[10].Value = Servicios.NroDocumento;

                parameter = new SqlParameter("@fechRecep", SqlDbType.VarChar)
                {
                    Size = 50,
                    SourceColumn = "fechRecep"
                };
                command.Parameters.Add(parameter);
                command.Parameters[11].Value = DateTime.Now.ToShortDateString();

                parameter = new SqlParameter("@recepcionadopor", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "recepcionadopor"
                };
                command.Parameters.Add(parameter);
                if (Servicios.RecepcionadoPor == null)
                    Servicios.RecepcionadoPor = "0";

                command.Parameters[12].Value = Servicios.RecepcionadoPor;

                parameter = new SqlParameter("@cotizacion", SqlDbType.VarChar)
                {
                    Size = 50,
                    SourceColumn = "cotizacion"
                };
                command.Parameters.Add(parameter);
                if (Servicios.RecepcionadoPor == null)
                    Servicios.RecepcionadoPor = "0";
                command.Parameters[13].Value = Servicios.cotizacion;
                parameter = new SqlParameter("@tipoServicio", SqlDbType.VarChar)
                {
                    Size = 250,
                    SourceColumn = "corizacion"
                };

                command.Parameters.Add(parameter);
                if (Servicios.RecepcionadoPor == null)
                    Servicios.RecepcionadoPor = "0";
                command.Parameters[14].Value = Servicios.tipoServicio;


                parameter = new SqlParameter("@Observacion", SqlDbType.VarChar)
                {
                    Size = 250,
                    SourceColumn = "Observacion"
                };


                command.Parameters.Add(parameter);
                if (Servicios.Observacion == null)
                    Servicios.Observacion = " ";
                command.Parameters[15].Value = Servicios.Observacion;

                command.ExecuteNonQuery();
                idServicios = Convert.ToInt32(command.Parameters["@idServicios"].Value);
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

        private static bod_Servicios ReadEntityServicios(object[] obj)
        {
            bod_Servicios servicios = new bod_Servicios();
            if (obj[0].GetType() != typeof(DBNull))
            {
                servicios.idServicio = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                servicios.Descripcion = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                servicios.fechaEmision = Convert.ToDateTime(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                servicios.idbodega = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                servicios.idDetalleOC = Convert.ToInt32(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                servicios.idEstado = Convert.ToInt32(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                servicios.idOrdenCompra = Convert.ToInt32(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                servicios.id_centroCosto = Convert.ToInt32(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                servicios.NroDocumento = obj[8].ToString();
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                servicios.UsuarioCreador = Convert.ToInt32(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                servicios.RecepcionadoPor = (obj[10].ToString());
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                servicios.fecRecepcion = (obj[11].ToString());
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                servicios.tipoServicio = (obj[12].ToString());
            }
            if (obj[13].GetType() != typeof(DBNull))
            {
                servicios.cotizacion = (obj[13].ToString());
            }
            if (obj[14].GetType() != typeof(DBNull))
            {
                servicios.Observacion = (obj[14].ToString());
            }
            return servicios;
        }

        public int ServicioYaIngresado(int idOc)
        {
            int num;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("bod_ValidaExisteServicio", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idDetalle", SqlDbType.Int)
                {
                    SourceColumn = "idDetalle"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = idOc;
                num = Convert.ToInt32(command1.ExecuteScalar());
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
            return num;
        }
    }
}

