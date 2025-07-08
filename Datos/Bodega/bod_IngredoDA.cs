namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class bod_IngredoDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public void Actualizar(bod_Ingreso ent)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_actualizarIngreso", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idingreso", SqlDbType.Int)
                {
                    SourceColumn = "idingreso"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = ent.idIngreso;
                parameter = new SqlParameter("@idMovimiento", SqlDbType.Int)
                {
                    SourceColumn = "idMovimiento"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = ent.idmovimiento;
                parameter = new SqlParameter("@idOrdenCompra", SqlDbType.Int)
                {
                    SourceColumn = "idOrdenCompra"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = ent.idOrdenCompra;
                parameter = new SqlParameter("@fechaEmision", SqlDbType.DateTime)
                {
                    SourceColumn = "fechaEmision"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = ent.fechaEmision;
                parameter = new SqlParameter("@Descripcion", SqlDbType.VarChar)
                {
                    SourceColumn = "Descripcion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = ent.Descripcion;
                parameter = new SqlParameter("@idUsuarioCreador", SqlDbType.Int)
                {
                    SourceColumn = "idUsuarioCreador"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = ent.idUsuarioCreador;
                parameter = new SqlParameter("@idUsuarioRetira", SqlDbType.Int)
                {
                    SourceColumn = "idUsuarioRetira"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = ent.idUsuarioRetira;
                parameter = new SqlParameter("@idEstado", SqlDbType.Int)
                {
                    SourceColumn = "idEstado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = ent.idEstado;
                parameter = new SqlParameter("@Neto", SqlDbType.Decimal)
                {
                    SourceColumn = "Neto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = ent.Neto;
                parameter = new SqlParameter("@idTipoDocumentoIngreso", SqlDbType.Int)
                {
                    SourceColumn = "idTipoDocumentoIngreso"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[9].Value = ent.idTipoDocumentoIngreso;
                parameter = new SqlParameter("@NroDocumento", SqlDbType.VarChar)
                {
                    SourceColumn = "NroDocumento"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[10].Value = ent.NroDocumento;
                parameter = new SqlParameter("@idbodega", SqlDbType.Int)
                {
                    SourceColumn = "idbodega"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[11].Value = ent.idbodega;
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

        public void EliminarIngreso(int id)
        {

            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand("Bod_EliminarIngreso", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter parameter = new SqlParameter("@idingreso", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idingreso"
                };
                command.Parameters.Add(parameter);
                command.Parameters[0].Value = id;

                command.ExecuteNonQuery();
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

        public bod_Ingreso Buscar(int idingreso)
        {
            bod_Ingreso ingreso2;
            bod_Ingreso ingreso = new bod_Ingreso();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_BuscarIngreso", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@idingreso", SqlDbType.Int, 50, "idingreso"));
            command1.Parameters[0].Value = idingreso;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        ingreso2 = ingreso;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    ingreso = ReadEntityIngreso(values);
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
            return ingreso2;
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

        public void CreaIngreso(out int idIngreso, bod_Ingreso ingreso)
        {
            idIngreso = 0;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand("Bod_CreaNuevoIngreso", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter parameter = new SqlParameter("@idIngreso", SqlDbType.Int)
                {
                    SourceColumn = "idIngreso"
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
                command.Parameters[1].Value = ingreso.idbodega;
                parameter = new SqlParameter("@idEstado", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idEstado"
                };
                command.Parameters.Add(parameter);
                command.Parameters[2].Value = ingreso.idEstado;
                parameter = new SqlParameter("@idOrdenCompra", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idOrdenCompra"
                };
                command.Parameters.Add(parameter);
                command.Parameters[3].Value = ingreso.idOrdenCompra;
                parameter = new SqlParameter("@idTipoDocumentoIngreso", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idTipoDocumentoIngreso"
                };
                command.Parameters.Add(parameter);
                command.Parameters[4].Value = ingreso.idTipoDocumentoIngreso;
                parameter = new SqlParameter("@idUsuarioCreador", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idUsuarioCreador"
                };
                command.Parameters.Add(parameter);
                command.Parameters[5].Value = ingreso.idUsuarioCreador;
                parameter = new SqlParameter("@idUsuarioRetira", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idUsuarioRetira"
                };
                command.Parameters.Add(parameter);
                command.Parameters[6].Value = ingreso.idUsuarioRetira;
                parameter = new SqlParameter("@Neto", SqlDbType.Decimal)
                {
                    Size = 50,
                    SourceColumn = "Neto"
                };
                command.Parameters.Add(parameter);
                command.Parameters[7].Value = ingreso.Neto;
                parameter = new SqlParameter("@NroDocumento", SqlDbType.VarChar)
                {
                    Size = 50,
                    SourceColumn = "NroDocumento"
                };
                command.Parameters.Add(parameter);
                command.Parameters[8].Value = ingreso.NroDocumento;
                parameter = new SqlParameter("@descripcion", SqlDbType.VarChar)
                {
                    Size = 200,
                    SourceColumn = "descripcion"
                };
                command.Parameters.Add(parameter);
                command.Parameters[9].Value = ingreso.Descripcion;
                parameter = new SqlParameter("@idmovimiento", SqlDbType.VarChar)
                {
                    Size = 250,
                    SourceColumn = "idmovimiento"
                };
                command.Parameters.Add(parameter);
                command.Parameters[10].Value = ingreso.idmovimiento;
                command.ExecuteNonQuery();
                idIngreso = Convert.ToInt32(command.Parameters["@idIngreso"].Value);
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

        private static bod_Ingreso ReadEntityIngreso(object[] obj)
        {
            bod_Ingreso ingreso = new bod_Ingreso();
            if (obj[0].GetType() != typeof(DBNull))
            {
                ingreso.idIngreso = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                ingreso.idmovimiento = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                ingreso.idOrdenCompra = Convert.ToInt32(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                ingreso.fechaEmision = Convert.ToDateTime(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                ingreso.Descripcion = obj[4].ToString();
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                ingreso.idUsuarioCreador = Convert.ToInt32(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                ingreso.idUsuarioRetira = Convert.ToInt32(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                ingreso.idEstado = Convert.ToInt32(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                ingreso.Neto = Convert.ToDecimal(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                ingreso.idTipoDocumentoIngreso = Convert.ToInt32(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                ingreso.NroDocumento = obj[10].ToString();
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                ingreso.idbodega = Convert.ToInt32(obj[11].ToString());
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                ingreso.UsuarioCreador = obj[12].ToString();
            }
            return ingreso;
        }
    }
}

