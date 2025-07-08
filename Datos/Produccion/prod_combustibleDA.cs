namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class prod_combustibleDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public prod_combustible BucarbyId(string id_Combustible)
        {
            prod_combustible _combustible2;
            prod_combustible _combustible = new prod_combustible();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("get_Mant_CombustibleById", connection);
            command1.CommandType = CommandType.StoredProcedure;
            SqlParameter parameter = new SqlParameter("@id_Combustible", SqlDbType.BigInt)
            {
                SourceColumn = "id_Combustible"
            };
            command1.Parameters.Add(parameter);
            command1.Parameters[0].Value = id_Combustible;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        _combustible2 = _combustible;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    _combustible = this.ReadEntityOT(values);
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
            return _combustible2;
        }

        public prod_combustible_OC BucarOCbyId(string oc)
        {
            prod_combustible_OC e_oc2;
            prod_combustible_OC e_oc = new prod_combustible_OC();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("get_Mant_CombustibleOCById", connection);
            command1.CommandType = CommandType.StoredProcedure;
            SqlParameter parameter = new SqlParameter("@oc", SqlDbType.BigInt)
            {
                SourceColumn = "oc"
            };
            command1.Parameters.Add(parameter);
            command1.Parameters[0].Value = oc;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        e_oc2 = e_oc;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    e_oc = this.ReadEntityOC(values);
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
            return e_oc2;
        }

        public prod_combustible CargaPorTipoCombus(string idOc, string idbodega)
        {
            prod_combustible _combustible2;
            prod_combustible _combustible = new prod_combustible();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("get_Mant_DatosCombustibleBOd", connection);
            command1.CommandType = CommandType.StoredProcedure;
            SqlParameter parameter = new SqlParameter("@idOc", SqlDbType.BigInt)
            {
                SourceColumn = "id_Combustible"
            };
            command1.Parameters.Add(parameter);
            SqlCommand command2 = command1;
            command2.Parameters[0].Value = idOc;
            parameter = new SqlParameter("@idbodega", SqlDbType.BigInt)
            {
                SourceColumn = "idbodega"
            };
            command2.Parameters.Add(parameter);
            command2.Parameters[1].Value = idbodega;
            DbDataReader reader = command2.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        _combustible2 = _combustible;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    _combustible = this.ReadEntityOT(values);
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
            return _combustible2;
        }

        public string insertupdateCombustible(prod_combustible entCombustible)
        {
            string str;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("mant_insertupdateCombustible", connection);
                command1.CommandType = CommandType.StoredProcedure;
                int num = entCombustible.id_combustible;
                SqlParameter parameter = new SqlParameter("@id_combustible", SqlDbType.BigInt)
                {
                    SourceColumn = "id_combustible"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = num;
                parameter = new SqlParameter("@fecha", SqlDbType.DateTime)
                {
                    SourceColumn = "fecha"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entCombustible.fecha;
                parameter = new SqlParameter("@tipo", SqlDbType.VarChar)
                {
                    SourceColumn = "tipo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entCombustible.tipo;
                parameter = new SqlParameter("@nro_interno", SqlDbType.VarChar)
                {
                    SourceColumn = "nro_interno"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entCombustible.nro_interno;
                parameter = new SqlParameter("@patente", SqlDbType.VarChar)
                {
                    SourceColumn = "patente"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entCombustible.patente;
                parameter = new SqlParameter("@odometro", SqlDbType.Float)
                {
                    SourceColumn = "odometro"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entCombustible.odometro;
                parameter = new SqlParameter("@ltrs_cargados", SqlDbType.Float)
                {
                    SourceColumn = "ltrs_cargados"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entCombustible.ltrs_cargados;
                parameter = new SqlParameter("@numeral_inicial", SqlDbType.Float)
                {
                    SourceColumn = "numeral_inicial"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = entCombustible.numeral_inicial;
                parameter = new SqlParameter("@numeral_final", SqlDbType.Float)
                {
                    SourceColumn = "numeral_final"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = entCombustible.numeral_final;
                parameter = new SqlParameter("@diferencia", SqlDbType.Float)
                {
                    SourceColumn = "diferencia"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[9].Value = entCombustible.diferencia;
                parameter = new SqlParameter("@nombre_conductor", SqlDbType.VarChar)
                {
                    SourceColumn = "nombre_conductor"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[10].Value = entCombustible.nombre_conductor;
                parameter = new SqlParameter("@nro_hoja_ruta", SqlDbType.BigInt)
                {
                    SourceColumn = "nro_hoja_ruta"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[11].Value = entCombustible.nro_hoja_ruta;
                parameter = new SqlParameter("@medicion_tanqueI", SqlDbType.Float)
                {
                    SourceColumn = "medicion_tanqueI"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[12].Value = entCombustible.medicion_tanqueI;
                parameter = new SqlParameter("@observaciones", SqlDbType.VarChar)
                {
                    SourceColumn = "observaciones"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[13].Value = entCombustible.observaciones;
                parameter = new SqlParameter("@fecha_ingreso", SqlDbType.DateTime)
                {
                    SourceColumn = "fecha_ingreso"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[14].Value = entCombustible.fecha_ingreso;
                parameter = new SqlParameter("@tipo_combustible", SqlDbType.Int)
                {
                    SourceColumn = "tipo_combustible"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[15].Value = entCombustible.tipo_combustible;
                parameter = new SqlParameter("@valor_unitario", SqlDbType.Float)
                {
                    SourceColumn = "valor_unitario"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x10].Value = entCombustible.valor_unitario;
                parameter = new SqlParameter("@total_monto", SqlDbType.Float)
                {
                    SourceColumn = "total_monto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x11].Value = entCombustible.total_monto;
                parameter = new SqlParameter("@total_comprado", SqlDbType.Float)
                {
                    SourceColumn = "total_comprado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x12].Value = entCombustible.total_comprado;
                parameter = new SqlParameter("@cantidad_comprada", SqlDbType.Float)
                {
                    SourceColumn = "cantidad_comprada"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x13].Value = entCombustible.cantidad_comprada;
                parameter = new SqlParameter("@oc", SqlDbType.BigInt)
                {
                    SourceColumn = "oc"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[20].Value = entCombustible.oc;
                parameter = new SqlParameter("@id_retorno", SqlDbType.BigInt)
                {
                    SourceColumn = "id_retorno"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x15].Direction = ParameterDirection.Output;
                command2.Parameters[0x15].Value = 0;
                parameter = new SqlParameter("@idbodega", SqlDbType.BigInt)
                {
                    SourceColumn = "idbodega"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x16].Value = entCombustible.idbodega;
                parameter = new SqlParameter("@medicion_tanqueF", SqlDbType.Float)
                {
                    SourceColumn = "medicion_tanqueF"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x17].Value = entCombustible.medicion_tanqueF;
                command2.ExecuteNonQuery();
                str = command2.Parameters["@id_retorno"].Value.ToString().ToString();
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

        private prod_combustible_OC ReadEntityOC(object[] obj)
        {
            prod_combustible_OC e_oc = new prod_combustible_OC();
            if (obj[0].GetType() != typeof(DBNull))
            {
                e_oc.valor_unitario = float.Parse(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                e_oc.total_monto = float.Parse(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                e_oc.total_comprado = float.Parse(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                e_oc.cantidad_comprada = float.Parse(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                e_oc.oc = Convert.ToInt32(obj[4].ToString());
            }
            return e_oc;
        }

        private prod_combustible ReadEntityOT(object[] obj)
        {
            prod_combustible _combustible = new prod_combustible();
            if (obj[0].GetType() != typeof(DBNull))
            {
                _combustible.id_combustible = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                _combustible.fecha = Convert.ToDateTime(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                _combustible.tipo = Convert.ToInt32(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                _combustible.nro_interno = obj[3].ToString();
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                _combustible.patente = obj[4].ToString();
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                _combustible.odometro = float.Parse(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                _combustible.ltrs_cargados = float.Parse(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                _combustible.numeral_inicial = float.Parse(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                _combustible.numeral_final = float.Parse(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                _combustible.diferencia = float.Parse(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                _combustible.nombre_conductor = obj[10].ToString();
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                _combustible.nro_hoja_ruta = new int?(Convert.ToInt32(obj[11].ToString()));
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                _combustible.medicion_tanqueI = float.Parse(obj[12].ToString());
            }
            if (obj[13].GetType() != typeof(DBNull))
            {
                _combustible.observaciones = obj[13].ToString();
            }
            if (obj[14].GetType() != typeof(DBNull))
            {
                _combustible.fecha_ingreso = Convert.ToDateTime(obj[14].ToString());
            }
            if (obj[15].GetType() != typeof(DBNull))
            {
                _combustible.tipo_combustible = Convert.ToInt32(obj[15].ToString());
            }
            if (obj[0x10].GetType() != typeof(DBNull))
            {
                _combustible.valor_unitario = float.Parse(obj[0x10].ToString());
            }
            if (obj[0x11].GetType() != typeof(DBNull))
            {
                _combustible.total_monto = float.Parse(obj[0x11].ToString());
            }
            if (obj[0x12].GetType() != typeof(DBNull))
            {
                _combustible.total_comprado = float.Parse(obj[0x12].ToString());
            }
            if (obj[0x13].GetType() != typeof(DBNull))
            {
                _combustible.cantidad_comprada = float.Parse(obj[0x13].ToString());
            }
            if (obj[20].GetType() != typeof(DBNull))
            {
                _combustible.oc = Convert.ToInt32(obj[20].ToString());
            }
            if (obj[0x15].GetType() != typeof(DBNull))
            {
                _combustible.idbodega = Convert.ToInt32(obj[0x15].ToString());
            }
            if (obj[0x16].GetType() != typeof(DBNull))
            {
                _combustible.medicion_tanqueF = float.Parse(obj[0x16].ToString());
            }
            return _combustible;
        }

        private prod_combustible_Salida ReadEntitySalida(object[] obj)
        {
            prod_combustible_Salida salida = new prod_combustible_Salida();
            if (obj[0].GetType() != typeof(DBNull))
            {
                salida.valor_unitario = float.Parse(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                salida.cantidad = float.Parse(obj[1].ToString());
            }
            return salida;
        }

        private prod_valor_combustible ReadEntityValor(object[] obj)
        {
            prod_valor_combustible _combustible = new prod_valor_combustible();
            if (obj[0].GetType() != typeof(DBNull))
            {
                _combustible.valorAddblue = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                _combustible.valorPetroleo = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                _combustible.stockAddblue = Convert.ToDecimal(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                _combustible.stockPetroleo = Convert.ToDecimal(obj[3].ToString());
            }
            return _combustible;
        }

        public prod_valor_combustible valorCombustible()
        {
            prod_valor_combustible _combustible2;
            prod_combustible _combustible1 = new prod_combustible();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("get_Mant_valorCombustible", connection);
            command1.CommandType = CommandType.StoredProcedure;
            DbDataReader reader = command1.ExecuteReader();
            prod_valor_combustible _combustible = new prod_valor_combustible();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        _combustible2 = _combustible;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    _combustible = this.ReadEntityValor(values);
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
            return _combustible2;
        }
    }
}

