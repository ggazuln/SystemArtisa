namespace Datos
{
    using Entidades;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class tall_DetObsConductorDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;
        private tall_DetObsConductor ent;

        public tall_DetObsConductor BuscarbyID(int id)
        {
            tall_DetObsConductor conductor2;
            tall_DetObsConductor conductor = new tall_DetObsConductor();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Tall_BuscarDetObservacionConductorId", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int, 50, "Id"));
            command1.Parameters[0].Value = id;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        conductor.MListPersonal = this.CargaMecanicoResponsable(id);
                        conductor2 = conductor;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    conductor = this.ReadEntityDetObservacionCond(values);
                }
            }
            catch (Exception)
            {
                throw new NotImplementedException();
            }
            finally
            {
                connection.Close();
                reader.Dispose();
            }
            return conductor2;
        }

        public List<tall_DetObsConductor> BuscarListabyID(int idobs, int numot)
        {
            List<tall_DetObsConductor> list2;
            List<tall_DetObsConductor> list = new List<tall_DetObsConductor>();
            this.ent = new tall_DetObsConductor();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Tall_ListaDetalleObservacion", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@numot", SqlDbType.Int));
            command1.Parameters[0].Value = numot;
            command1.Parameters.Add(new SqlParameter("@idobs", SqlDbType.VarChar, 50, "idobs"));
            command1.Parameters[1].Value = idobs;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        reader.Close();
                        list2 = list;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    this.ent = this.ReadEntityDetObservacionCond(values);
                    list.Add(this.ent);
                }
            }
            catch (Exception)
            {
                list2 = list;
            }
            finally
            {
                connection.Close();
            }
            return list2;
        }


        // Asegúrate de que el método sea público
        public int validarAsignacionTecnico(string mecanico, int idorden)
        {
            int salida = 0;

            using (SqlConnection connection = new SqlConnection(cadenaConexion))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command1 = new SqlCommand("tall_validaAsignacionMecanico", connection))
                    {
                        command1.CommandType = CommandType.StoredProcedure;
                        command1.Parameters.Add(new SqlParameter("@mecanico", SqlDbType.VarChar, 50));
                        command1.Parameters["@mecanico"].Value = mecanico;
                        command1.Parameters.Add(new SqlParameter("@idorden", SqlDbType.Int));
                        command1.Parameters["@idorden"].Value = idorden;

                        // Utilizar ExecuteScalar para obtener el valor de conteo
                        object result = command1.ExecuteScalar();
                        if (result != null)
                        {
                            salida = Convert.ToInt32(result);
                        }
                    }
                }
                catch (Exception ex)
                {

                    salida = 0;
                 }
            }

            return salida;
        }

        private IList<mant_prod_personal> CargaMecanicoResponsable(int id)
        {
            IList<mant_prod_personal> list2;
            List<mant_prod_personal> list = new List<mant_prod_personal>();
            mant_prod_personal item = new mant_prod_personal();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Mant_ListaMecanicoResponsable", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@id", SqlDbType.Int, 50, "id"));
            command1.Parameters[0].Value = id;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        list2 = list;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    item = this.ReanEntityListadoMecanico(values);
                    list.Add(item);
                }
            }
            finally
            {
                connection.Close();
                reader.Dispose();
            }
            return list2;
        }

        public void EliminarMecanico(string nombre, int idSolDetalle)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Tall_EliminarEmpleado", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@nombre", SqlDbType.VarChar)
                {
                    SourceColumn = "nombre"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = nombre;
                parameter = new SqlParameter("@idSolDetalle", SqlDbType.Int)
                {
                    SourceColumn = "idSolDetalle"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = idSolDetalle;
                command2.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw new NotImplementedException();
            }
            finally
            {
                connection.Close();
            }
        }

        public void InsMecanicoResponsable(int idpersona, string nombre, int idTrabajo, int idot)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Tall_InsMecanicoResponsable", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@nombre", SqlDbType.VarChar)
                {
                    SourceColumn = "nombre"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = nombre;
                parameter = new SqlParameter("@id", SqlDbType.Int)
                {
                    SourceColumn = "id"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = idTrabajo;
                parameter = new SqlParameter("@idpersona", SqlDbType.Int)
                {
                    SourceColumn = "idpersona"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = idpersona;
                parameter = new SqlParameter("@numOt", SqlDbType.Int)
                {
                    SourceColumn = "numOt"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = idot;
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

        public int InsUpDetalleObservacion(tall_DetObsConductor entOt, int numot)
        {
            int num;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Tall_InsUpDetalleObservacion", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id_observacion", SqlDbType.Int)
                {
                    SourceColumn = "id_observacion"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entOt.Id_observacion;
                parameter = new SqlParameter("@fechacreacion", SqlDbType.DateTime)
                {
                    SourceColumn = "fechacreacion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entOt.Fechacreacion;
                parameter = new SqlParameter("@TotalHH", SqlDbType.VarChar)
                {
                    SourceColumn = "TotalHH"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entOt.TotalHH;
                parameter = new SqlParameter("@mecanicoResponsable", SqlDbType.Int)
                {
                    SourceColumn = "mecanicoResponsable"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entOt.MecanicoResponsable;
                parameter = new SqlParameter("@motivoNorealizado", SqlDbType.Int)
                {
                    SourceColumn = "motivoNorealizado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entOt.MotivoNorealizado;
                parameter = new SqlParameter("@usuariocreador", SqlDbType.Int)
                {
                    SourceColumn = "usuariocreador"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entOt.Usuariocreador;
                parameter = new SqlParameter("@motivodemora", SqlDbType.Int)
                {
                    SourceColumn = "Motivodemora"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entOt.Motivodemora;
                parameter = new SqlParameter("@observacion", SqlDbType.VarChar, 150)
                {
                    SourceColumn = "observacion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = entOt.Observacion;
                parameter = new SqlParameter("@ejecucionTrabajo", SqlDbType.Bit)
                {
                    SourceColumn = "ejecucionTrabajo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = entOt.EjecucionTrabajo;
                parameter = new SqlParameter("@IdnumSolicitud", SqlDbType.Int)
                {
                    SourceColumn = "IdnumSolicitud"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[9].Value = entOt.IdnumSolicitud;
                parameter = new SqlParameter("@id", SqlDbType.Int)
                {
                    SourceColumn = "id"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[10].Value = entOt.Id;
                parameter = new SqlParameter("@IdCentroCosto", SqlDbType.Int)
                {
                    SourceColumn = "IdCentroCosto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[11].Value = entOt.IdCentroCosto;
                parameter = new SqlParameter("@numot", SqlDbType.Int)
                {
                    SourceColumn = "numot"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[12].Value = numot;
                parameter = new SqlParameter("@subsistema", SqlDbType.VarChar)
                {
                    SourceColumn = "subsistema"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[13].Value = entOt.Subsistema;
                parameter = new SqlParameter("@idTipoRequerimiento", SqlDbType.Int)
                {
                    SourceColumn = "idTipoRequerimiento"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[14].Value = entOt.idTipoRequerimiento;
                parameter = new SqlParameter("@retorno", SqlDbType.Int)
                {
                    SourceColumn = "@retorno"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[15].Direction = ParameterDirection.Output;
                command2.Parameters[15].Value = 0;
                parameter = new SqlParameter("@sistema", SqlDbType.VarChar)
                {
                    SourceColumn = "sistema"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[16].Value = entOt.Sistema;
                parameter = new SqlParameter("@taller", SqlDbType.VarChar)
                {
                    SourceColumn = "taller"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[17].Value = entOt.Taller;
                parameter = new SqlParameter("@severidad", SqlDbType.VarChar)
                {
                    SourceColumn = "severidad"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[18].Value = entOt.Severidad;
                command2.ExecuteNonQuery();
                num = Convert.ToInt32(command2.Parameters["@retorno"].Value);
            }
            catch (Exception)
            {
                throw new NotImplementedException();
            }
            finally
            {
                connection.Close();
            }
            return num;
        }

        public void InsUpDetalleSalidaObservacion(string tipo, int idCreado, int idOt)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Tall_InsUpDetalleSalidaObservacion", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@tipo", SqlDbType.Int)
                {
                    SourceColumn = "tipo"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = tipo;
                parameter = new SqlParameter("@numSalida", SqlDbType.Int)
                {
                    SourceColumn = "numSalida"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = idCreado;
                parameter = new SqlParameter("@idOt", SqlDbType.VarChar)
                {
                    SourceColumn = "idOt"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = idOt;
                command2.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw new NotImplementedException();
            }
            finally
            {
                connection.Close();
            }
        }

        public void NuevoMotivoFalla(string motivo)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Tall_InsMotivoFalla", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@motivo", SqlDbType.VarChar)
                {
                    SourceColumn = "motivo"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = motivo;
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

        public void NuevoMotivoNoReparacion(out int idIngreso, string motivo, int tipo)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand("Tall_InsMotivoReparacion", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter parameter = new SqlParameter("@motivo", SqlDbType.VarChar)
                {
                    SourceColumn = "motivo"
                };
                command.Parameters.Add(parameter);
                command.Parameters[0].Value = motivo;
                parameter = new SqlParameter("@tipo", SqlDbType.Int)
                {
                    SourceColumn = "tipo"
                };
                command.Parameters.Add(parameter);
                command.Parameters[1].Value = tipo;
                parameter = new SqlParameter("@idIngreso", SqlDbType.Int)
                {
                    SourceColumn = "idIngreso"
                };
                command.Parameters.Add(parameter);
                command.Parameters[2].Direction = ParameterDirection.Output;
                command.Parameters[2].Value = 0;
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

        private tall_DetObsConductor ReadEntityDetObservacionCond(object[] obj)
        {
            this.ent = new tall_DetObsConductor();
            if (obj[0].GetType() != typeof(DBNull))
            {
                this.ent.Id = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                this.ent.Id_observacion = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                this.ent.Fechacreacion = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                this.ent.TotalHH = obj[3].ToString();
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                this.ent.MecanicoResponsable = Convert.ToInt32(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                this.ent.MotivoNorealizado = Convert.ToInt32(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                this.ent.Usuariocreador = Convert.ToInt32(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                this.ent.Observacion = obj[7].ToString();
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                this.ent.Motivodemora = Convert.ToInt32(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                this.ent.EjecucionTrabajo = Convert.ToBoolean(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                this.ent.IdnumSolicitud = Convert.ToInt32(obj[10].ToString());
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                this.ent.IdCentroCosto = Convert.ToInt32(obj[11].ToString());
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                this.ent.Mecanico = obj[12].ToString();
            }

            try
            {
                if (obj[13].GetType() != typeof(DBNull))
                {
                    this.ent.CentroCosto = obj[13].ToString();
                }
            }
            catch (Exception)
            {
            }
            if (obj[14].GetType() != typeof(DBNull))
            {
                this.ent.Subsistema = obj[14].ToString();
            }
            if (obj[15].GetType() != typeof(DBNull))
            {
                this.ent.idTipoRequerimiento = Convert.ToInt32(obj[15].ToString());
            }
            if (obj[16].GetType() != typeof(DBNull))
            {
                this.ent.Sistema = (obj[16].ToString());
            }
            if (obj[17].GetType() != typeof(DBNull))
            {
                this.ent.Taller = (obj[17].ToString());
            }
            if (obj[18].GetType() != typeof(DBNull))
            {
                this.ent.Severidad = (obj[18].ToString());
            }
            return this.ent;
        }

        private mant_prod_personal ReanEntityListadoMecanico(object[] obj)
        {
            mant_prod_personal _personal = new mant_prod_personal();
            if (obj[0].GetType() != typeof(DBNull))
            {
                _personal.nombre = obj[0].ToString();
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                _personal.id = Convert.ToInt32(obj[1].ToString());
            }
            return _personal;
        }
    }
}

