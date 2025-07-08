namespace Datos.Produccion
{
    using Entidades;
    using Entidades.Produccion;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class prod_rendiciones_anticiposDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public prod_rendiciones_anticipos BuscarbyID(string idPersonal)
        {
            prod_rendiciones_anticipos _anticipos2;
            prod_rendiciones_anticipos _anticipos = new prod_rendiciones_anticipos();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Prod_Get_RendicionesAnticipos", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@idPersonal", SqlDbType.Int, 50, "idPersonal"));
            command1.Parameters[0].Value = Convert.ToInt32(idPersonal);
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        _anticipos2 = _anticipos;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    _anticipos = this.ReadEntityDetOT(values);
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
            return _anticipos2;
        }

        public void CambiarEstadoSolicitudDep(int id, int estado)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_CambiarEstadoDeposito", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id", SqlDbType.Int)
                {
                    SourceColumn = "id"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = id;
                parameter = new SqlParameter("@estado", SqlDbType.Int)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = estado;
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

        public List<prod_contabilidad> CargaDepositoCabeceraVOU(string numcaja)
        {
            List<prod_contabilidad> list2;
            List<prod_contabilidad> list = new List<prod_contabilidad>();
            prod_contabilidad item = new prod_contabilidad();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Rep_Carga_CabeceraContabilidadVOU", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@numcaja", SqlDbType.Int, 50, "numcaja"));
            command1.Parameters[0].Value = numcaja;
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
                    item = this.ReadEntityCargaCabeceraVOU(values);
                    list.Add(item);
                }
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
            return list2;
        }

        public List<prod_contabilidad> CargaDepositoDetalleVOU(string numcaja)
        {
            List<prod_contabilidad> list2;
            List<prod_contabilidad> list = new List<prod_contabilidad>();
            prod_contabilidad item = new prod_contabilidad();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Rep_CargaDepositoDetalleVOU", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@numcaja", SqlDbType.Int, 50, "numcaja"));
            command1.Parameters[0].Value = numcaja;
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
                    item = this.ReadEntityCargaVOU(values);
                    list.Add(item);
                }
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
            return list2;
        }

        public void Eliminar(string idPersonal, string idRendicion)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_eliminar_rendicion_anticipo", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idPersonal", SqlDbType.Int)
                {
                    SourceColumn = "idPersonal"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = idPersonal;
                parameter = new SqlParameter("@idRendicion", SqlDbType.Int)
                {
                    SourceColumn = "idRendicion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = idRendicion;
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

        public void EliminarSolDeposito(int id, int estado, string obs)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_EliminarSolDeposito", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id", SqlDbType.Int)
                {
                    SourceColumn = "id"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = id;
                parameter = new SqlParameter("@estado", SqlDbType.Int)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = estado;
                parameter = new SqlParameter("@obs", SqlDbType.VarChar)
                {
                    SourceColumn = "obs"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = obs;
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

        public void EnviarPlanillaDeposito(int estado, string numcaja)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_EnviarPlanillaDeposito", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@estado", SqlDbType.Int)
                {
                    SourceColumn = "estado"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = estado;
                parameter = new SqlParameter("@numcaja", SqlDbType.VarChar)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = numcaja;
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

        public string insertRendicionesAnticipos(prod_rendiciones_anticipos entRendiciones)
        {
            string str;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Prod_insUpdateRendicionesAnticipos", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@IdPersonal", SqlDbType.BigInt)
                {
                    SourceColumn = "IdPersonal"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entRendiciones.id_personal;
                parameter = new SqlParameter("@obs_solicitante", SqlDbType.VarChar, 500)
                {
                    SourceColumn = "obs_solicitante"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entRendiciones.obs_solicitante;
                parameter = new SqlParameter("@monto_anticipo", SqlDbType.Decimal)
                {
                    SourceColumn = "monto_anticipo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entRendiciones.monto_anticipo;
                parameter = new SqlParameter("@obs_aprobador", SqlDbType.VarChar, 500)
                {
                    SourceColumn = "obs_aprobador"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entRendiciones.obs_aprobador;
                parameter = new SqlParameter("@estado", SqlDbType.Int)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entRendiciones.estado;
                command2.ExecuteNonQuery();
                str = "1";
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
            return str;
        }

        public string insertRendicionesAnticiposAprobador(prod_rendiciones_anticipos entRendiciones)
        {
            string str;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Prod_insUpdateRendicionesAnticiposAprobador", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@IdPersonal", SqlDbType.BigInt)
                {
                    SourceColumn = "IdPersonal"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entRendiciones.id_personal;
                parameter = new SqlParameter("@IdRendicion", SqlDbType.BigInt)
                {
                    SourceColumn = "IdRendicion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entRendiciones.id_rendicion;
                parameter = new SqlParameter("@ctacte", SqlDbType.VarChar, 20)
                {
                    SourceColumn = "ctacte"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entRendiciones.ctacte;
                parameter = new SqlParameter("@IdBanco", SqlDbType.Int)
                {
                    SourceColumn = "IdBanco"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entRendiciones.idbanco;
                parameter = new SqlParameter("@obs_aprobador", SqlDbType.VarChar, 500)
                {
                    SourceColumn = "obs_aprobador"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entRendiciones.obs_aprobador;
                parameter = new SqlParameter("@monto_anticipo", SqlDbType.Decimal)
                {
                    SourceColumn = "monto_anticipo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entRendiciones.monto_anticipo;
                parameter = new SqlParameter("@obs_aprobador", SqlDbType.VarChar, 500)
                {
                    SourceColumn = "obs_aprobador"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entRendiciones.obs_aprobador;
                parameter = new SqlParameter("@estado", SqlDbType.Int)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = entRendiciones.estado;
                command2.ExecuteNonQuery();
                str = "1";
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
            return str;
        }

        public string NuevaCaja()
        {
            string str;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_ObtenNuevaCaja", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@numcaja", SqlDbType.VarChar, 10)
                {
                    SourceColumn = "numcaja"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Direction = ParameterDirection.Output;
                command1.Parameters[0].Value = 0;
                command1.ExecuteNonQuery();
                str = command1.Parameters["@numcaja"].Value.ToString();
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
            return str;
        }

        private prod_contabilidad ReadEntityCargaCabeceraVOU(object[] obj)
        {
            prod_contabilidad _contabilidad = new prod_contabilidad();
            int index = 0;
            if (obj[index].GetType() != typeof(DBNull))
            {
                _contabilidad.ctipRegistro = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.ccodEmpresa = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.crutEmpresaDV = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.cfecha = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.ctipVoucher = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.cnumVoucher = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.cimpCheque = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.cEvouTipoGen = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.cnumcaja = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.cEvouID = obj[index].ToString();
            }
            return _contabilidad;
        }

        private prod_contabilidad ReadEntityCargaVOU(object[] obj)
        {
            prod_contabilidad _contabilidad = new prod_contabilidad();
            int index = 0;
            if (obj[index].GetType() != typeof(DBNull))
            {
                _contabilidad.dtipRegistro = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.dcodCuenta = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.dglosaConcepto = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.dcodResultadoo = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.dtipoMov = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.dmonto = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.dcodDoc = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.dnumDoc = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.dfechaVencimiento = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.dRUT = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.dRutExt = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.dcliprov = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.dNombre = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.ddireccion = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.dcomuna = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.dciudad = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.dtelefono = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.dfax = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.dgiro = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.demail = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.dcodTributaria = obj[index].ToString();
            }
            if (obj[index++].GetType() != typeof(DBNull))
            {
                _contabilidad.dmovComra = obj[index].ToString();
            }
            return _contabilidad;
        }

        private prod_rendiciones_anticipos ReadEntityDetOT(object[] obj)
        {
            prod_rendiciones_anticipos _anticipos = new prod_rendiciones_anticipos();
            if (obj[0].GetType() != typeof(DBNull))
            {
                _anticipos.id_rendicion = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                _anticipos.rut = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                _anticipos.nombre = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                _anticipos.ctacte = obj[3].ToString();
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                _anticipos.idbanco = Convert.ToInt32(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                _anticipos.nombreBanco = obj[5].ToString();
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                _anticipos.saldo_actual = Convert.ToDecimal(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                _anticipos.monto_base = Convert.ToDecimal(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                _anticipos.obs_solicitante = obj[8].ToString();
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                _anticipos.monto_anticipo = Convert.ToDecimal(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                _anticipos.obs_aprobador = obj[9].ToString();
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                _anticipos.monto_deposito = Convert.ToDecimal(obj[11].ToString());
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                _anticipos.saldo_proyectado = Convert.ToDecimal(obj[12].ToString());
            }
            if (obj[13].GetType() != typeof(DBNull))
            {
                _anticipos.check_estado = Convert.ToBoolean(obj[13].ToString());
            }
            if (obj[14].GetType() != typeof(DBNull))
            {
                _anticipos.estado = Convert.ToInt32(obj[14].ToString());
            }
            return _anticipos;
        }

        public void SolicitarDeposito(int idPersonal)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_SolicitarDeposito", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idPersonal", SqlDbType.Int)
                {
                    SourceColumn = "idPersonal"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = idPersonal;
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
    }
}

