namespace Datos
{
    using Entidades;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class prod_detalle_gastosDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public string ActualizaEstado(string estado, string id)
        {
            string str;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_updateEstadoViaje", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@estado", SqlDbType.Int)
                {
                    SourceColumn = "estado"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = estado;
                parameter = new SqlParameter("@id", SqlDbType.Int)
                {
                    SourceColumn = "id"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = id;
                command2.ExecuteNonQuery();
                str = command2.Parameters["@id"].Value.ToString();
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

        public List<prod_rendiciones_fechas> BuscarBloquedasFechasbyID(string id_viaje)
        {
            List<prod_rendiciones_fechas> list2;
            List<prod_rendiciones_fechas> list = new List<prod_rendiciones_fechas>();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("sp_get_bloqueadasFechas", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@id_viaje", SqlDbType.Int, 50, "id_viaje"));
            command1.Parameters[0].Value = Convert.ToInt32(id_viaje);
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
                    prod_rendiciones_fechas item = new prod_rendiciones_fechas();
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    if (values[0].GetType() != typeof(DBNull))
                    {
                        item.id_viaje = Convert.ToInt32(values[0].ToString());
                    }
                    if (values[1].GetType() != typeof(DBNull))
                    {
                        item.fecha = Convert.ToDateTime(values[1].ToString());
                    }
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
                reader.Dispose();
            }
            return list2;
        }

        public prod_detalle_gastos BuscarbyID(string id_viaje, string id_gasto)
        {
            prod_detalle_gastos _gastos2;
            prod_detalle_gastos _gastos = new prod_detalle_gastos();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("prod_get_DetGastosByID", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@id_viaje", SqlDbType.Int, 50, "id_viaje"));
            command1.Parameters[0].Value = Convert.ToInt32(id_viaje);
            command1.Parameters.Add(new SqlParameter("@id_gasto", SqlDbType.Int, 50, "id_gasto"));
            command1.Parameters[1].Value = Convert.ToInt32(id_gasto);
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        _gastos2 = _gastos;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    _gastos = this.ReadEntityDetOT(values);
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
            return _gastos2;
        }

        public List<prod_rendiciones_fechas> BuscarRendicionesFechasbyID(string id_viaje)
        {
            List<prod_rendiciones_fechas> list2;
            List<prod_rendiciones_fechas> list = new List<prod_rendiciones_fechas>();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("sp_get_rendicionesFechas", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@id_viaje", SqlDbType.Int, 50, "id_viaje"));
            command1.Parameters[0].Value = Convert.ToInt32(id_viaje);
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
                    prod_rendiciones_fechas item = new prod_rendiciones_fechas();
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    if (values[0].GetType() != typeof(DBNull))
                    {
                        item.id_viaje = Convert.ToInt32(values[0].ToString());
                    }
                    if (values[1].GetType() != typeof(DBNull))
                    {
                        item.fecha = Convert.ToDateTime(values[1].ToString());
                    }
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
                reader.Dispose();
            }
            return list2;
        }

        public void Eliminar(string idViaje, string idGasto)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_eliminar_det_gastos", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id_viaje", SqlDbType.Int)
                {
                    SourceColumn = "id_viaje"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = idViaje;
                parameter = new SqlParameter("@idGasto", SqlDbType.Int)
                {
                    SourceColumn = "idGasto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = idGasto;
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

        public void EliminarRendicion(string idViaje, string idDetalle)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_delete_rendicion", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id_viaje", SqlDbType.Int)
                {
                    SourceColumn = "id_viaje"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = idViaje;
                parameter = new SqlParameter("@id_detalle", SqlDbType.Int)
                {
                    SourceColumn = "id_detalle"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = idDetalle;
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

        public string insertDetalleGastos(prod_detalle_gastos entdetGastos)
        {
            string str;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_insertupdateDetalleGastos", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id_orden_trabajo", SqlDbType.BigInt)
                {
                    SourceColumn = "id_orden_trabajo"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entdetGastos.id_orden_trabajo;
                parameter = new SqlParameter("@idDetalleGasto", SqlDbType.Int)
                {
                    SourceColumn = "@idDetalleGasto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Direction = ParameterDirection.Output;
                command2.Parameters[1].Value = entdetGastos.idDetalleGasto;
                parameter = new SqlParameter("@fecha", SqlDbType.DateTime)
                {
                    SourceColumn = "fecha"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entdetGastos.fecha;
                parameter = new SqlParameter("@nroDias", SqlDbType.Int)
                {
                    SourceColumn = "nroDias"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entdetGastos.nroDias;
                parameter = new SqlParameter("@totalViaticos", SqlDbType.BigInt)
                {
                    SourceColumn = "totalViaticos"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entdetGastos.totalViaticos;
                parameter = new SqlParameter("@fondoRedimir", SqlDbType.BigInt)
                {
                    SourceColumn = "fondoRedimir"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entdetGastos.fondoRedimir;
                parameter = new SqlParameter("@depositos1", SqlDbType.BigInt)
                {
                    SourceColumn = "depositos1"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entdetGastos.depositos1;
                parameter = new SqlParameter("@totalRecibido", SqlDbType.BigInt)
                {
                    SourceColumn = "totalRecibido"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = entdetGastos.totalRecibido;
                parameter = new SqlParameter("@totalGastos", SqlDbType.BigInt)
                {
                    SourceColumn = "totalGastos"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = entdetGastos.totalGastos;
                parameter = new SqlParameter("@saldo", SqlDbType.BigInt)
                {
                    SourceColumn = "saldo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[9].Value = entdetGastos.saldo;
                parameter = new SqlParameter("@infracciones", SqlDbType.BigInt)
                {
                    SourceColumn = "infracciones"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[10].Value = entdetGastos.infracciones;
                parameter = new SqlParameter("@incidentesViajes", SqlDbType.BigInt)
                {
                    SourceColumn = "incidentesViajes"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[11].Value = entdetGastos.incidentesViajes;
                parameter = new SqlParameter("@incidentesCliente", SqlDbType.BigInt)
                {
                    SourceColumn = "incidentesCliente"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[12].Value = entdetGastos.incidentesCliente;
                parameter = new SqlParameter("@comentarios", SqlDbType.VarChar)
                {
                    SourceColumn = "comentarios"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[13].Value = entdetGastos.comentarios;
                parameter = new SqlParameter("@id_estado", SqlDbType.VarChar)
                {
                    SourceColumn = "id_estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[14].Value = entdetGastos.id_estado;
                parameter = new SqlParameter("@id_conductor", SqlDbType.VarChar)
                {
                    SourceColumn = "id_conductor"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[15].Value = entdetGastos.id_conductor;
                command2.ExecuteNonQuery();
                str = command2.Parameters["@idDetalleGasto"].Value.ToString();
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

        public string insertDetalleRendicion(prod_detalle_rendicion entdetRendicion)
        {
            string str;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_inserorupdate_rendicion", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id_viaje", SqlDbType.Int)
                {
                    SourceColumn = "id_viaje"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entdetRendicion.id_viaje;
                parameter = new SqlParameter("@id_detalle", SqlDbType.Int)
                {
                    SourceColumn = "@id_detalle"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entdetRendicion.id_detalle;
                parameter = new SqlParameter("@id_tipo_rendicion", SqlDbType.Int)
                {
                    SourceColumn = "id_tipo_rendicion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entdetRendicion.id_tipo_rendicion;
                parameter = new SqlParameter("@descripcion", SqlDbType.VarChar)
                {
                    SourceColumn = "descripcion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entdetRendicion.descripcion;
                parameter = new SqlParameter("@deposito", SqlDbType.Float)
                {
                    SourceColumn = "deposito"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entdetRendicion.deposito;
                parameter = new SqlParameter("@gasto", SqlDbType.Float)
                {
                    SourceColumn = "gasto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entdetRendicion.gasto;
                command2.ExecuteNonQuery();
                str = command2.Parameters["@id_detalle"].Value.ToString();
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

        public string insertRendicionesFechas(prod_rendiciones_fechas entrendFechas)
        {
            string str;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_insertorupdate_rendicionesfechas", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id_viaje", SqlDbType.BigInt)
                {
                    SourceColumn = "id_viaje"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entrendFechas.id_viaje;
                parameter = new SqlParameter("@fecha", SqlDbType.Date)
                {
                    SourceColumn = "fecha"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entrendFechas.fecha.ToString("yyyy-MM-dd");
                command2.ExecuteNonQuery();
                str = "OK";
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

        public string limpiarRendicionesFechas(int id_viaje)
        {
            string str;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_limpiar_rendicionesfechas", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id_viaje", SqlDbType.BigInt)
                {
                    SourceColumn = "id_viaje"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = id_viaje;
                command1.ExecuteNonQuery();
                str = "OK";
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

        public void prod_cerrarRendicionGastos(string id_viaje, int id_conductor)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_cerrarRendicionGastos", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id_viaje", SqlDbType.VarChar)
                {
                    SourceColumn = "id_viaje"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = id_viaje;
                parameter = new SqlParameter("@id_conductor", SqlDbType.Int)
                {
                    SourceColumn = "id_conductor"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = id_conductor;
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

        public void prod_creaRendicionGastos(string id_viaje, int id_conductor)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_creaRendicionGastos", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id_viaje", SqlDbType.VarChar)
                {
                    SourceColumn = "id_viaje"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = id_viaje;
                parameter = new SqlParameter("@id_conductor", SqlDbType.Int)
                {
                    SourceColumn = "id_conductor"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = id_conductor;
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

        private prod_detalle_gastos ReadEntityDetOT(object[] obj)
        {
            prod_detalle_gastos _gastos = new prod_detalle_gastos();
            if (obj[0].GetType() != typeof(DBNull))
            {
                _gastos.id_orden_trabajo = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                _gastos.idDetalleGasto = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                _gastos.fecha = Convert.ToDateTime(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                _gastos.nroPejaes = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                _gastos.nroDias = Convert.ToInt32(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                _gastos.totalPeajes = Convert.ToInt32(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                _gastos.totalViaticos = Convert.ToInt32(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                _gastos.totalCarga = Convert.ToInt32(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                _gastos.Romana = Convert.ToInt32(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                _gastos.Estacionamiento = Convert.ToInt32(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                _gastos.otros = Convert.ToInt32(obj[10].ToString());
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                _gastos.fondoRedimir = Convert.ToInt32(obj[11].ToString());
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                _gastos.depositos1 = Convert.ToInt32(obj[12].ToString());
            }
            if (obj[13].GetType() != typeof(DBNull))
            {
                _gastos.depositos2 = Convert.ToInt32(obj[13].ToString());
            }
            if (obj[14].GetType() != typeof(DBNull))
            {
                _gastos.depositos3 = Convert.ToInt32(obj[14].ToString());
            }
            if (obj[15].GetType() != typeof(DBNull))
            {
                _gastos.depositos4 = Convert.ToInt32(obj[15].ToString());
            }
            if (obj[0x10].GetType() != typeof(DBNull))
            {
                _gastos.depositos5 = Convert.ToInt32(obj[0x10].ToString());
            }
            if (obj[0x11].GetType() != typeof(DBNull))
            {
                _gastos.totalRecibido = Convert.ToInt32(obj[0x11].ToString());
            }
            if (obj[0x12].GetType() != typeof(DBNull))
            {
                _gastos.totalGastos = Convert.ToInt32(obj[0x12].ToString());
            }
            if (obj[0x13].GetType() != typeof(DBNull))
            {
                _gastos.saldo = Convert.ToInt32(obj[0x13].ToString());
            }
            if (obj[20].GetType() != typeof(DBNull))
            {
                _gastos.infracciones = Convert.ToBoolean(obj[20].ToString());
            }
            if (obj[0x15].GetType() != typeof(DBNull))
            {
                _gastos.incidentesViajes = Convert.ToBoolean(obj[0x15].ToString());
            }
            if (obj[0x16].GetType() != typeof(DBNull))
            {
                _gastos.incidentesCliente = Convert.ToBoolean(obj[0x16].ToString());
            }
            if (obj[0x17].GetType() != typeof(DBNull))
            {
                _gastos.id_estado = Convert.ToInt32(obj[0x17].ToString());
            }
            if (obj[0x18].GetType() != typeof(DBNull))
            {
                _gastos.otros_gastos = Convert.ToDecimal(obj[0x18].ToString());
            }
            if (obj[0x19].GetType() != typeof(DBNull))
            {
                _gastos.otros_depositos = Convert.ToDecimal(obj[0x19].ToString());
            }
            if (obj[0x1a].GetType() != typeof(DBNull))
            {
                _gastos.editar = Convert.ToInt32(obj[0x1a].ToString());
            }
            if (obj[0x1b].GetType() != typeof(DBNull))
            {
                _gastos.comentarios = obj[0x1b].ToString();
            }
            return _gastos;
        }
    }
}

