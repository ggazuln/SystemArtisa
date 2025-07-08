namespace Datos
{
    using Entidades;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class bod_ordenCompraDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public void ActualizaFechaEnvio(int id, string fecha, string usuario)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_envioAproveedorFecha", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idordencompra", SqlDbType.Int)
                {
                    SourceColumn = "idordencompra"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = id;
                parameter = new SqlParameter("@fecha", SqlDbType.VarChar)
                {
                    SourceColumn = "fecha"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = fecha;
                parameter = new SqlParameter("@usuario", SqlDbType.VarChar)
                {
                    SourceColumn = "usuario"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = usuario;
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

        public void ActualizarOrdenCompra(int idordenCompra)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_actualizarOrdenCompra", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idOrden_Compra", SqlDbType.Int)
                {
                    SourceColumn = "idOrden_Compra"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = idordenCompra;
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

        public DataTable Bod_ReporteCompra(int mes, int idbodega, int ano)
        {
            DataTable table2;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_ReporteCompra", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@mes", SqlDbType.Int, 50, "mes"));
            command1.Parameters[0].Value = mes;
            command1.Parameters.Add(new SqlParameter("@idbodega", SqlDbType.Int, 50, "idbodega"));
            command1.Parameters[1].Value = idbodega;
            command1.Parameters.Add(new SqlParameter("@ano", SqlDbType.Int, 50, "ano"));
            command1.Parameters[2].Value = ano;
            DbDataReader reader = command1.ExecuteReader();
            DataTable table = new DataTable();
            try
            {
                table.Load(reader);
                table2 = table;
            }
            catch (Exception)
            {
                table2 = null;
            }
            finally
            {
                connection.Close();
                reader.Dispose();
            }
            return table2;
        }

        public DataTable Bod_ReporteMovimiento(int mes, int ano)
        {
            DataTable table2;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_ReporteMovimientoBodega", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@mes", SqlDbType.Int, 50, "mes"));
            command1.Parameters[0].Value = mes;
            command1.Parameters.Add(new SqlParameter("@ano", SqlDbType.Int, 50, "ano"));
            command1.Parameters[1].Value = ano;
            DbDataReader reader = command1.ExecuteReader();
            DataTable table = new DataTable();
            try
            {
                table.Load(reader);
                table2 = table;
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
            return table2;
        }

        // Validado 
        public bod_ordenCompra BuscarbyID(int idOrdenCompra)
        {
            bod_ordenCompra compra2;
            bod_ordenCompra compra = new bod_ordenCompra();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_BuscarOrdenCompraId", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@id", SqlDbType.Int, 50, "@id"));
            command1.Parameters[0].Value = idOrdenCompra;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        compra2 = compra;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    compra = this.ReadentOrdenCompra(values);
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
            return compra2;
        }

        public string BuscarProveedor(int idProveedor)
        {
            string str2;
            mant_prod_rutas _rutas1 = new mant_prod_rutas();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_Get_Proveedor", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@idProveedor", SqlDbType.Int, 50, "id"));
            command1.Parameters[0].Value = idProveedor;
            DbDataReader reader = command1.ExecuteReader();
            string str = "";
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        str2 = str;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    str = values[0].ToString();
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
            return str2;
        }

        public void CerrarOrdencompra(int idOc)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_cerrarOrdencompra", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idOrden_Compra", SqlDbType.Int)
                {
                    SourceColumn = "idOrden_Compra"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = idOc;
                command1.ExecuteNonQuery();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
        }

        public void CierreAnticipado(bod_ordenCompra entOrdenCompra)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_CierreAnticipadoOc", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idordencompra", SqlDbType.Int)
                {
                    SourceColumn = "idordencompra"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entOrdenCompra.idOrdenCompra;
                parameter = new SqlParameter("@usuario", SqlDbType.VarChar)
                {
                    SourceColumn = "usuario"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entOrdenCompra.usuario;
                parameter = new SqlParameter("@detalle", SqlDbType.VarChar)
                {
                    SourceColumn = "detalle"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entOrdenCompra.detalleCierre;
                parameter = new SqlParameter("@estado", SqlDbType.Int)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entOrdenCompra.estado;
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

        public void EnviaAproveedor(string idordencompra)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_envioAproveedor", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idordencompra", SqlDbType.Int)
                {
                    SourceColumn = "idordencompra"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = idordencompra;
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

        public void FirmaDigital(int idorndenCompra, int estado, string user)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_FirmaDigitalOC", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idOrden_Compra", SqlDbType.VarChar)
                {
                    Size = 50,
                    SourceColumn = "idOrden_Compra"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = idorndenCompra;
                parameter = new SqlParameter("@estado", SqlDbType.VarChar)
                {
                    Size = 50,
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = estado;
                parameter = new SqlParameter("@user", SqlDbType.VarChar)
                {
                    Size = 100,
                    SourceColumn = "user"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = user;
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

        public IList<bod_ordenCompra> getListadoOrdenCompra(string idbodega, string numOrdenCompra, string desde, string hasta, string numSolicitud, string tipoSolicitud, string estado, string solicitadoPor, int pagina, out int cantRegistros, int filas)
        {
            IList<bod_ordenCompra> list2;
            List<bod_ordenCompra> list = new List<bod_ordenCompra>();
            bod_ordenCompra item = new bod_ordenCompra();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command = new SqlCommand("Bod_get_Bit_ListaOrdenCompra", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.Add(new SqlParameter("@desde", SqlDbType.VarChar, 50, "desde"));
            command.Parameters[0].Value = desde;
            command.Parameters.Add(new SqlParameter("@hasta", SqlDbType.VarChar, 50, "hasta"));
            command.Parameters[1].Value = hasta;
            command.Parameters.Add(new SqlParameter("@numSolicitud", SqlDbType.VarChar, 50, "numSolicitud"));
            command.Parameters[2].Value = numSolicitud;
            command.Parameters.Add(new SqlParameter("@tipoSolicitud", SqlDbType.VarChar, 50, "tipoSolicitud"));
            command.Parameters[3].Value = tipoSolicitud;
            command.Parameters.Add(new SqlParameter("@estado", SqlDbType.VarChar, 50, "estado"));
            command.Parameters[4].Value = estado;
            command.Parameters.Add(new SqlParameter("@solicitadoPor", SqlDbType.VarChar, 50, "solicitadoPor"));
            command.Parameters[5].Value = solicitadoPor;
            command.Parameters.Add(new SqlParameter("@numOrdenCompra", SqlDbType.VarChar, 50, "numOrdenCompra"));
            command.Parameters[6].Value = numOrdenCompra;
            command.Parameters.Add(new SqlParameter("@pagina", SqlDbType.Int, 50, "pagina"));
            command.Parameters[7].Value = pagina;
            command.Parameters.Add(new SqlParameter("@cantRegistros", SqlDbType.Int, 50, "cantRegistros"));
            command.Parameters[8].Direction = ParameterDirection.Output;
            command.Parameters[8].Value = 0;
            command.Parameters.Add(new SqlParameter("@filas", SqlDbType.Int, 50, "filas"));
            command.Parameters[9].Value = filas;
            command.Parameters.Add(new SqlParameter("@idbodega", SqlDbType.Int, 50, "idbodega"));
            command.Parameters[10].Value = idbodega;
            DbDataReader reader = command.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        reader.Close();
                        cantRegistros = Convert.ToInt32(command.Parameters[7].Value);
                        list2 = list;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    item = ReadEntityTraeListadoOrdenCompra(values);
                    list.Add(item);
                }
            }
            catch (Exception)
            {
                cantRegistros = 0;
                list2 = list;
            }
            finally
            {
                connection.Close();
            }
            return list2;
        }

        public DataTable getListadoOrdenCompraDat(string idbodega, string numOrdenCompra, string desde, string hasta, string numSolicitud, string tipoSolicitud, string estado, string solicitadoPor, int pagina, out int cantRegistros, int filas)
        {
            DataTable table2;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_get_Bit_ListaOrdenCompra", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@desde", SqlDbType.VarChar, 50, "desde"));
            command1.Parameters[0].Value = desde;
            command1.Parameters.Add(new SqlParameter("@hasta", SqlDbType.VarChar, 50, "hasta"));
            command1.Parameters[1].Value = hasta;
            command1.Parameters.Add(new SqlParameter("@numSolicitud", SqlDbType.VarChar, 50, "numSolicitud"));
            command1.Parameters[2].Value = numSolicitud;
            command1.Parameters.Add(new SqlParameter("@tipoSolicitud", SqlDbType.VarChar, 50, "tipoSolicitud"));
            command1.Parameters[3].Value = tipoSolicitud;
            command1.Parameters.Add(new SqlParameter("@estado", SqlDbType.VarChar, 50, "estado"));
            command1.Parameters[4].Value = estado;
            command1.Parameters.Add(new SqlParameter("@solicitadoPor", SqlDbType.VarChar, 50, "solicitadoPor"));
            command1.Parameters[5].Value = solicitadoPor;
            command1.Parameters.Add(new SqlParameter("@numOrdenCompra", SqlDbType.VarChar, 50, "numOrdenCompra"));
            command1.Parameters[6].Value = numOrdenCompra;
            command1.Parameters.Add(new SqlParameter("@pagina", SqlDbType.Int, 50, "pagina"));
            command1.Parameters[7].Value = pagina;
            command1.Parameters.Add(new SqlParameter("@cantRegistros", SqlDbType.Int, 50, "cantRegistros"));
            command1.Parameters[8].Direction = ParameterDirection.Output;
            command1.Parameters[8].Value = 0;
            command1.Parameters.Add(new SqlParameter("@filas", SqlDbType.Int, 50, "filas"));
            command1.Parameters[9].Value = filas;
            command1.Parameters.Add(new SqlParameter("@idbodega", SqlDbType.Int, 50, "idbodega"));
            command1.Parameters[10].Value = idbodega;
            DbDataReader reader = command1.ExecuteReader();
            DataTable table = new DataTable();
            cantRegistros = 0;
            try
            {
                table.Load(reader);
                table2 = table;
            }
            catch (Exception)
            {
                table2 = null;
            }
            finally
            {
                connection.Close();
                reader.Dispose();
            }
            return table2;
        }

        public void IngresarRechazo(string rechazo, string usuario, int idordencompra)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_ingresarRechazo", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idordencompra", SqlDbType.Int)
                {
                    SourceColumn = "idordencompra"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = idordencompra;
                parameter = new SqlParameter("@usuario", SqlDbType.VarChar)
                {
                    SourceColumn = "usuario"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = usuario;
                parameter = new SqlParameter("@rechazo", SqlDbType.VarChar)
                {
                    SourceColumn = "rechazo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = rechazo;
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

        //SP Validado 

        public void insUpdOrdenCompra(out int idOrden, bod_ordenCompra entOrdenCompra)
        {
            idOrden = 0;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand("Bod_insertUpdateOC", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter parameter = new SqlParameter("@idOrden_Compra", SqlDbType.Int)
                {
                    SourceColumn = "idOrden_Compra"
                };
                command.Parameters.Add(parameter);
                command.Parameters[0].Direction = ParameterDirection.Output;
                command.Parameters[0].Value = 0;
                parameter = new SqlParameter("@numSolicitud", SqlDbType.VarChar)
                {
                    Size = 50,
                    SourceColumn = "numSolicitud"
                };
                command.Parameters.Add(parameter);
                command.Parameters[1].Value = entOrdenCompra.numSolicitud;
                parameter = new SqlParameter("@fechaEmision", SqlDbType.VarChar)
                {
                    Size = 13,
                    SourceColumn = "fechaEmision"
                };
                command.Parameters.Add(parameter);
                command.Parameters[2].Value = entOrdenCompra.fechaEmision;
                parameter = new SqlParameter("@tipoOrden", SqlDbType.Int)
                {
                    SourceColumn = "tipoOrden"
                };
                command.Parameters.Add(parameter);
                command.Parameters[3].Value = entOrdenCompra.tipoOrdenCompra;
                parameter = new SqlParameter("@descripcion", SqlDbType.VarChar)
                {
                    Size = 200,
                    SourceColumn = "descripcion"
                };
                command.Parameters.Add(parameter);
                command.Parameters[4].Value = entOrdenCompra.descripcion;
                parameter = new SqlParameter("@idUsuario", SqlDbType.Int)
                {
                    SourceColumn = "idUsuario"
                };
                command.Parameters.Add(parameter);
                command.Parameters[5].Value = entOrdenCompra.idUsuario;
                parameter = new SqlParameter("@estado", SqlDbType.Int)
                {
                    SourceColumn = "estado"
                };
                command.Parameters.Add(parameter);
                command.Parameters[6].Value = entOrdenCompra.estado;
                parameter = new SqlParameter("@idProveedor", SqlDbType.Int)
                {
                    SourceColumn = "idProveedor"
                };
                command.Parameters.Add(parameter);
                command.Parameters[7].Value = entOrdenCompra.idProveedor;
                parameter = new SqlParameter("@idbodega", SqlDbType.Int)
                {
                    SourceColumn = "idbodega"
                };
                command.Parameters.Add(parameter);
                command.Parameters[8].Value = entOrdenCompra.idbodega;
                parameter = new SqlParameter("@idOC", SqlDbType.Int)
                {
                    SourceColumn = "idOC"
                };
                command.Parameters.Add(parameter);
                command.Parameters[9].Value = entOrdenCompra.idOrdenCompra;
                parameter = new SqlParameter("@neto", SqlDbType.Decimal)
                {
                    SourceColumn = "neto"
                };
                command.Parameters.Add(parameter);
                command.Parameters[10].Value = entOrdenCompra.neto;
                parameter = new SqlParameter("@descuento", SqlDbType.Decimal)
                {
                    SourceColumn = "descuento"
                };
                command.Parameters.Add(parameter);
                command.Parameters[11].Value = entOrdenCompra.descuento;
                parameter = new SqlParameter("@porcentajedescuento", SqlDbType.Decimal)
                {
                    SourceColumn = "porcentajedescuento"
                };
                command.Parameters.Add(parameter);
                command.Parameters[12].Value = entOrdenCompra.porcentajedescuento;
                parameter = new SqlParameter("@subtotal", SqlDbType.Decimal)
                {
                    SourceColumn = "subtotal"
                };
                command.Parameters.Add(parameter);
                command.Parameters[13].Value = entOrdenCompra.subtotal;
                parameter = new SqlParameter("@iva", SqlDbType.Decimal)
                {
                    SourceColumn = "iva"
                };
                command.Parameters.Add(parameter);
                command.Parameters[14].Value = entOrdenCompra.iva;
                parameter = new SqlParameter("@total", SqlDbType.Decimal)
                {
                    SourceColumn = "total"
                };
                command.Parameters.Add(parameter);
                command.Parameters[15].Value = entOrdenCompra.total;
                parameter = new SqlParameter("@idbodegaDestino", SqlDbType.Int)
                {
                    SourceColumn = "idbodegaDestino"
                };
                command.Parameters.Add(parameter);
                command.Parameters[0x10].Value = entOrdenCompra.idbodegaDestino;
                parameter = new SqlParameter("@idCentroCosto", SqlDbType.VarChar)
                {
                    SourceColumn = "idCentroCosto"
                };
                command.Parameters.Add(parameter);
                command.Parameters[0x11].Value = entOrdenCompra.idCentrocosto;
                parameter = new SqlParameter("@impuesto", SqlDbType.Decimal)
                {
                    SourceColumn = "impuesto"
                };
                command.Parameters.Add(parameter);
                command.Parameters[0x12].Value = entOrdenCompra.impuesto;
                entOrdenCompra.pdfNota = "";
                parameter = new SqlParameter("@notaPdf", SqlDbType.VarChar)
                {
                    SourceColumn = "notaPdf"
                };
                command.Parameters.Add(parameter);
                command.Parameters[0x13].Value = entOrdenCompra.pdfNota;
                if (entOrdenCompra.Archivo == null)
                    entOrdenCompra.Archivo = "";
                parameter = new SqlParameter("@Archivo", SqlDbType.VarChar)
                {
                    SourceColumn = "Archivo"
                };
                command.Parameters.Add(parameter);
                command.Parameters[20].Value = entOrdenCompra.Archivo;


                parameter = new SqlParameter("@empresa", SqlDbType.VarChar)
                {
                    SourceColumn = "empresa"
                };
                command.Parameters.Add(parameter);
                if (entOrdenCompra.empresa == null)
                    entOrdenCompra.empresa = "";
                command.Parameters[21].Value = entOrdenCompra.empresa;


                command.ExecuteNonQuery();
                idOrden = Convert.ToInt32(command.Parameters["@idOrden_Compra"].Value);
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

        private static bod_ordenCompra ReadEntityTraeListadoOrdenCompra(object[] obj)
        {
            bod_ordenCompra compra = new bod_ordenCompra();
            if (obj[0].GetType() != typeof(DBNull))
            {
                compra.idOrdenCompra = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                compra.numFactura = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                compra.numSolicitud = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                compra.proveedor = obj[3].ToString();
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                compra.descripcion = obj[4].ToString();
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                compra.fechaEmision = obj[5].ToString();
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                compra.fechaIngreso = obj[6].ToString();
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                compra.usuario = obj[7].ToString();
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                compra.total = Convert.ToDecimal(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                compra.estadodes = obj[9].ToString();
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                compra.bodegaDestino = obj[10].ToString();
            }
            return compra;
        }

        //Validado
        private bod_ordenCompra ReadentOrdenCompra(object[] obj)
        {
            bod_ordenCompra compra = new bod_ordenCompra();
            if (obj[0].GetType() != typeof(DBNull))
            {
                compra.idOrdenCompra = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                compra.numSolicitud = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                compra.fechaEmision = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                compra.tipoOrdenCompra = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                compra.descripcion = obj[4].ToString();
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                compra.idUsuario = Convert.ToInt32(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                compra.idProveedor = Convert.ToInt32(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                compra.estado = Convert.ToInt32(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                compra.neto = Convert.ToDecimal(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                compra.descuento = Convert.ToDecimal(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                compra.porcentajedescuento = Convert.ToDecimal(obj[10].ToString());
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                compra.subtotal = Convert.ToDecimal(obj[11].ToString());
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                compra.iva = Convert.ToDecimal(obj[12].ToString());
            }
            if (obj[13].GetType() != typeof(DBNull))
            {
                compra.total = Convert.ToDecimal(obj[13].ToString());
            }
            if (obj[14].GetType() != typeof(DBNull))
            {
                compra.idbodega = Convert.ToInt32(obj[14].ToString());
            }
            if (obj[15].GetType() != typeof(DBNull))
            {
                compra.tipoDocumento = Convert.ToInt32(obj[15].ToString());
            }
            if (obj[16].GetType() != typeof(DBNull))
            {
                compra.fechaEnvio = Convert.ToDateTime(obj[16].ToString());
            }
            if (obj[17].GetType() != typeof(DBNull))
            {
                compra.idbodegaDestino = Convert.ToInt16(obj[17].ToString());
            }
            if (obj[18].GetType() != typeof(DBNull))
            {
                compra.idCentrocosto = obj[18].ToString();
            }
            try
            {
                if (obj[19].GetType() != typeof(DBNull))
                {
                    compra.firmaDigital = Convert.ToInt32(obj[19].ToString());
                }
                if (obj[20].GetType() != typeof(DBNull))
                {
                    compra.rechazo = obj[20].ToString();
                }
                if (obj[21].GetType() != typeof(DBNull))
                {
                    compra.user_aprobador = obj[21].ToString();
                }
                if (obj[22].GetType() != typeof(DBNull))
                {
                    compra.impuesto = Convert.ToDecimal(obj[22].ToString());
                }
                if (obj[23].GetType() != typeof(DBNull))
                {
                    compra.fechaFirma = Convert.ToDateTime(obj[23].ToString());
                }
                if (obj[24].GetType() != typeof(DBNull))
                {
                    compra.fechaAnulacion = Convert.ToDateTime(obj[24].ToString());
                }
                if (obj[25].GetType() != typeof(DBNull))
                {
                    compra.usuarioAnulacion = obj[25].ToString();
                }
                if (obj[26].GetType() != typeof(DBNull))
                {
                    compra.fechaPago = Convert.ToDateTime(obj[26].ToString());
                }
                if (obj[27].GetType() != typeof(DBNull))
                {
                    compra.pagadoPor = obj[27].ToString();
                }
                if (obj[28].GetType() != typeof(DBNull))
                {
                    compra.pdfNota = obj[28].ToString();
                }
                if (obj[29].GetType() != typeof(DBNull))
                {
                    compra.Archivo = obj[29].ToString();
                }
                try
                {
                    if (obj[30].GetType() != typeof(DBNull))
                    {
                        compra.netoActual = Convert.ToDecimal(obj[30].ToString());
                    }
                }
                catch (Exception exception1)
                {
                    throw exception1;
                }
                if (obj[31].GetType() != typeof(DBNull))
                {
                    compra.empresa = obj[31].ToString();
                }
            }
            catch (Exception exception2)
            {
                throw exception2;
            }
            return compra;
        }
    }
}

