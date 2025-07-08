

namespace Datos
{
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;
    using Entidades;
    public class bod_IngredoDA
    {

        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;



        public bod_Ingreso Buscar(int idingreso)
        {
            bod_Ingreso entIngreso = new bod_Ingreso();
            SqlConnection cnn;
            cnn = new SqlConnection(cadenaConexion);
            cnn.Open();
            SqlCommand command = new SqlCommand("Bod_BuscarIngreso", cnn);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(new SqlParameter("@idingreso", SqlDbType.Int, 50, "idingreso"));
            command.Parameters[0].Value = idingreso;
            DbDataReader reader = (DbDataReader)command.ExecuteReader();
            try
            {
                // check if reader hase any value then return true otherwise return false
                while (reader.Read())
                {
                    object[] obj = new object[reader.FieldCount];
                    reader.GetValues(obj);
                    entIngreso = ReadEntityIngreso(obj);
                    
                } return entIngreso;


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

        private static bod_Ingreso ReadEntityIngreso(object[] obj)
        {

            bod_Ingreso entIngreso = new bod_Ingreso();

            if (obj[0].GetType() != typeof(System.DBNull))
            {
                entIngreso.idIngreso = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(System.DBNull))
            {
                entIngreso.idmovimiento = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(System.DBNull))
            {
                entIngreso.idOrdenCompra = Convert.ToInt32(obj[2].ToString());
            }

            if (obj[3].GetType() != typeof(System.DBNull))
            {
                entIngreso.fechaEmision = Convert.ToDateTime(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(System.DBNull))
            {
                entIngreso.Descripcion = obj[4].ToString();
            }
            if (obj[5].GetType() != typeof(System.DBNull))
            {
                entIngreso.idUsuarioCreador = Convert.ToInt32(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(System.DBNull))
            {
                entIngreso.idUsuarioRetira = Convert.ToInt32(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(System.DBNull))
            {
                entIngreso.idEstado = Convert.ToInt32(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(System.DBNull))
            {
                entIngreso.Neto = Convert.ToDecimal(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(System.DBNull))
            {
                entIngreso.idTipoDocumentoIngreso = Convert.ToInt32(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(System.DBNull))
            {
                entIngreso.NroDocumento = obj[10].ToString();
            }
            if (obj[11].GetType() != typeof(System.DBNull))
            {
                entIngreso.idbodega = Convert.ToInt32(obj[11].ToString());
            }
             if (obj[12].GetType() != typeof(System.DBNull))
            {
                entIngreso.UsuarioCreador =  obj[12].ToString() ;
            }
            
            return entIngreso;


        }
        public void Actualizar(bod_Ingreso ent)
        {
            SqlConnection cnn = new SqlConnection(cadenaConexion);
            try
            {
                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_actualizarIngreso", cnn);
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter param;
                param = new SqlParameter("@idingreso", SqlDbType.Int);
                param.SourceColumn = "idingreso";
                command.Parameters.Add(param);
                command.Parameters[0].Value = ent.idIngreso;
                param = new SqlParameter("@idMovimiento", SqlDbType.Int);
                param.SourceColumn = "idMovimiento";
                command.Parameters.Add(param);
                command.Parameters[1].Value = ent.idmovimiento;
                param = new SqlParameter("@idOrdenCompra", SqlDbType.Int);
                param.SourceColumn = "idOrdenCompra";
                command.Parameters.Add(param);
                command.Parameters[2].Value = ent.idOrdenCompra;
                param = new SqlParameter("@fechaEmision", SqlDbType.DateTime);
                param.SourceColumn = "fechaEmision";
                command.Parameters.Add(param);
                command.Parameters[3].Value = ent.fechaEmision;
                param = new SqlParameter("@Descripcion", SqlDbType.VarChar);
                param.SourceColumn = "Descripcion";
                command.Parameters.Add(param);
                command.Parameters[4].Value = ent.Descripcion;
                param = new SqlParameter("@idUsuarioCreador", SqlDbType.Int);
                param.SourceColumn = "idUsuarioCreador";
                command.Parameters.Add(param);
                command.Parameters[5].Value = ent.idUsuarioCreador;
                param = new SqlParameter("@idUsuarioRetira", SqlDbType.Int);
                param.SourceColumn = "idUsuarioRetira";
                command.Parameters.Add(param);
                command.Parameters[6].Value = ent.idUsuarioRetira;

                param = new SqlParameter("@idEstado", SqlDbType.Int);
                param.SourceColumn = "idEstado";
                command.Parameters.Add(param);
                command.Parameters[7].Value = ent.idEstado;

                param = new SqlParameter("@Neto", SqlDbType.Decimal);
                param.SourceColumn = "Neto";
                command.Parameters.Add(param);
                command.Parameters[8].Value = ent.Neto;
                param = new SqlParameter("@idTipoDocumentoIngreso", SqlDbType.Int);
                param.SourceColumn = "idTipoDocumentoIngreso";
                command.Parameters.Add(param);
                command.Parameters[9].Value = ent.idTipoDocumentoIngreso;
                param = new SqlParameter("@NroDocumento", SqlDbType.VarChar);
                param.SourceColumn = "NroDocumento";
                command.Parameters.Add(param);
                command.Parameters[10].Value = ent.NroDocumento;
                param = new SqlParameter("@idbodega", SqlDbType.Int);
                param.SourceColumn = "idbodega";
                command.Parameters.Add(param);
                command.Parameters[11].Value = ent.idbodega;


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

        public void CreaIngreso(out int idIngreso, bod_Ingreso ingreso)
        {
            idIngreso = 0;
            SqlConnection cnn = new SqlConnection(cadenaConexion);

            try
            {

                cnn.Open();
                SqlCommand command = new SqlCommand("Bod_CreaNuevoIngreso", cnn);
                command.CommandType = CommandType.StoredProcedure;
                SqlParameter param;
                param = new SqlParameter("@idIngreso", SqlDbType.Int);
                param.SourceColumn = "idIngreso";
                command.Parameters.Add(param);
                command.Parameters[0].Direction = ParameterDirection.Output;
                command.Parameters[0].Value = 0;

                param = new SqlParameter("@idBodega", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idBodega";
                command.Parameters.Add(param);
                command.Parameters[1].Value = ingreso.idbodega;

                param = new SqlParameter("@idEstado", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idEstado";
                command.Parameters.Add(param);
                command.Parameters[2].Value = ingreso.idEstado;

                param = new SqlParameter("@idOrdenCompra", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idOrdenCompra";
                command.Parameters.Add(param);
                command.Parameters[3].Value = ingreso.idOrdenCompra;

                param = new SqlParameter("@idTipoDocumentoIngreso", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idTipoDocumentoIngreso";
                command.Parameters.Add(param);
                command.Parameters[4].Value = ingreso.idTipoDocumentoIngreso;

                param = new SqlParameter("@idUsuarioCreador", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idUsuarioCreador";
                command.Parameters.Add(param);
                command.Parameters[5].Value = ingreso.idUsuarioCreador;

                param = new SqlParameter("@idUsuarioRetira", SqlDbType.Int);
                param.Size = 50;
                param.SourceColumn = "idUsuarioRetira";
                command.Parameters.Add(param);
                command.Parameters[6].Value = ingreso.idUsuarioRetira;

                param = new SqlParameter("@Neto", SqlDbType.Decimal);
                param.Size = 50;
                param.SourceColumn = "Neto";
                command.Parameters.Add(param);
                command.Parameters[7].Value = ingreso.Neto;

                param = new SqlParameter("@NroDocumento", SqlDbType.VarChar);
                param.Size = 50;
                param.SourceColumn = "NroDocumento";
                command.Parameters.Add(param);
                command.Parameters[8].Value = ingreso.NroDocumento;


                param = new SqlParameter("@descripcion", SqlDbType.VarChar);
                param.Size = 200;
                param.SourceColumn = "descripcion";
                command.Parameters.Add(param);
                command.Parameters[9].Value = ingreso.Descripcion;

                param = new SqlParameter("@idmovimiento", SqlDbType.VarChar);
                param.Size = 250;
                param.SourceColumn = "idmovimiento";
                command.Parameters.Add(param);
                command.Parameters[10].Value = ingreso.idmovimiento;

                command.ExecuteNonQuery();
                idIngreso = Convert.ToInt32(command.Parameters["@idIngreso"].Value);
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

        public int BuscarbyOC(int idOc)
        {
            {
                SqlConnection cnn = new SqlConnection(cadenaConexion);

                try
                {

                    cnn.Open();
                    SqlCommand command = new SqlCommand("Bod_BuscarbyOC", cnn);
                    command.CommandType = CommandType.StoredProcedure;

                    SqlParameter param;

                    param = new SqlParameter("@idOC", SqlDbType.Int);
                    param.SourceColumn = "idOC";
                    command.Parameters.Add(param);
                    command.Parameters[0].Value = idOc;

                    return (Convert.ToInt32(command.ExecuteScalar()));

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
    }
}