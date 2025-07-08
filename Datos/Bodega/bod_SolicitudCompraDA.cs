namespace Datos
{
    using Entidades;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class bod_SolicitudCompraDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;
        private bod_SolicitudCompra entSolicitudCompra;

        public DataTable bod_reporteSolicitudCompra(int mes, int ano, int idbodega, string tip)
        {
            DataTable table2;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command = (tip != "Old") ? new SqlCommand("Bod_ReporteSolicitudesNew", connection) : new SqlCommand("Bod_ReporteSolicitudes", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add(new SqlParameter("@mes", SqlDbType.Int, 50, "mes"));
            command.Parameters[0].Value = mes;
            command.Parameters.Add(new SqlParameter("@ano", SqlDbType.Int, 50, "ano"));
            command.Parameters[1].Value = ano;
            command.Parameters.Add(new SqlParameter("@idbodega", SqlDbType.Int, 50, "ano"));
            command.Parameters[2].Value = idbodega;
            DbDataReader reader = command.ExecuteReader();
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

        public void Borrar(int iddetalle)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_EliminarDetalleSolicitud", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@Id", SqlDbType.Int)
                {
                    SourceColumn = "Id"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = iddetalle;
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

        public DataTable BuscarpdfbyidoC(int idOrdenCompra)
        {

            DataTable dataTable = new DataTable("Tbl_DetalleOrdenCompra");
            string selectCommandText = "";
            selectCommandText = ("SELECT c.Codigo, c.Descripcion,  Total * 1.19 Total FROM tbl_detalleOrdenCompra a INNER JOIN tbl_servicios b on a.Id = b.iddetalleoc " +
            "inner join Tbl_Producto c ON a.idProducto = c.idProducto " +
            "inner join Tbl_CentroCosto d on d.idCentroCosto = b.id_centroCosto " +
            "WHERE a.idOC =" + idOrdenCompra.ToString());
            new SqlDataAdapter(selectCommandText, cadenaConexion).Fill(dataTable);
            return dataTable;
        }

        public bod_SolicitudCompra BuscarbyIDSolicitud(int idSolicitud)
        {
            bod_SolicitudCompra entSolicitudCompra;
            this.entSolicitudCompra = new bod_SolicitudCompra();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_get_Bit_BuscarbyIDSolicitud", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@idSolicitud", SqlDbType.Int, 50, "idSolicitud"));
            command1.Parameters[0].Value = idSolicitud;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        reader.Close();
                        entSolicitudCompra = this.entSolicitudCompra;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    this.entSolicitudCompra = this.ReadEntityTraeListadoSolicitud(values);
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
            return entSolicitudCompra;
        }

        public void CerrarSolicitud(string idsolicitud, string detalle)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_SolicitudCerrar", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idSolicitud_Compra", SqlDbType.Int)
                {
                    SourceColumn = "idSolicitud_Compra"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = idsolicitud;
                parameter = new SqlParameter("@observacion", SqlDbType.VarChar)
                {
                    SourceColumn = "observacion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = detalle;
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

        public string EliminarSolicitud(int idsolicitud, string observacion, string usuario)
        {
            string str2;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_get_Bit_SolicitudEliminar", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idSolicitud_Compra", SqlDbType.Int)
                {
                    SourceColumn = "idSolicitud_Compra"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = idsolicitud;
                parameter = new SqlParameter("@observacion", SqlDbType.VarChar)
                {
                    SourceColumn = "observacion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = observacion;
                parameter = new SqlParameter("@usuario", SqlDbType.VarChar)
                {
                    SourceColumn = "usuario"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = usuario;
                parameter = new SqlParameter("@retorno", SqlDbType.Int)
                {
                    SourceColumn = "retorno"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Direction = ParameterDirection.Output;
                command2.Parameters[3].Value = 0;
                command2.ExecuteNonQuery();
                string str = command2.Parameters["@retorno"].Value.ToString();
                if (string.IsNullOrEmpty(str))

                {
                    str = "0";
                }
                str2 = str;
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
            return str2;
        }

        public IList<bod_SolicitudCompra> getListadoSolicitudes(string desde, string hasta, string numSolicitud, string tipoSolicitud, string estado, string solicitadoPor, int pagina, out int cantRegistros, int filas, int idbodega)
        {
            IList<bod_SolicitudCompra> list2;
            List<bod_SolicitudCompra> list = new List<bod_SolicitudCompra>();
            bod_SolicitudCompra item = new bod_SolicitudCompra();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command = new SqlCommand("Bod_get_Bit_ListaSolicitud", connection)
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
            command.Parameters.Add(new SqlParameter("@pagina", SqlDbType.Int, 50, "pagina"));
            command.Parameters[6].Value = pagina;
            command.Parameters.Add(new SqlParameter("@cantRegistros", SqlDbType.Int, 50, "cantRegistros"));
            command.Parameters[7].Direction = ParameterDirection.Output;
            command.Parameters[7].Value = 0;
            command.Parameters.Add(new SqlParameter("@filas", SqlDbType.Int, 50, "filas"));
            command.Parameters[8].Value = filas;
            command.Parameters.Add(new SqlParameter("@idbodega", SqlDbType.Int, 50, "idbodega"));
            command.Parameters[9].Value = idbodega;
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
                    item = this.ReadEntityTraeListadoSolicitud(values);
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

        public int insertUpdate(bod_SolicitudCompra entSolicitud)
        {
            int num;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_insertUpdateSolicitudCompra", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idSolicitud_Compra", SqlDbType.Int)
                {
                    SourceColumn = "idSolicitud_Compra"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Direction = ParameterDirection.Output;
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = 0;
                parameter = new SqlParameter("@numSolicitud", SqlDbType.VarChar)
                {
                    Size = 50,
                    SourceColumn = "numSolicitud"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = 0;
                parameter = new SqlParameter("@fechaEmision", SqlDbType.VarChar)
                {
                    Size = 13,
                    SourceColumn = "fechaEmision"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entSolicitud.fechaEmision;
                parameter = new SqlParameter("@tipoSolicitud", SqlDbType.Int)
                {
                    SourceColumn = "tipoSolicitud"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entSolicitud.tipoSolicitud;
                parameter = new SqlParameter("@descripcion", SqlDbType.VarChar)
                {
                    Size = 150,
                    SourceColumn = "descripcion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entSolicitud.descripcion;
                parameter = new SqlParameter("@idUsuario", SqlDbType.Int)
                {
                    SourceColumn = "idUsuario"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entSolicitud.idUsuario;
                parameter = new SqlParameter("@estado", SqlDbType.Int)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entSolicitud.estado;
                parameter = new SqlParameter("@UsuarioAprobador", SqlDbType.Int)
                {
                    SourceColumn = "UsuarioAprobador"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = entSolicitud.UsuarioAprobador;
                parameter = new SqlParameter("@fechaAprobacion", SqlDbType.VarChar)
                {
                    Size = 13,
                    SourceColumn = "fechaAprobacion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = entSolicitud.fechaAprobacion;
                parameter = new SqlParameter("@idbodega", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idbodega"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[9].Value = entSolicitud.idbodega;
                parameter = new SqlParameter("@idSolicitud", SqlDbType.Int)
                {
                    Size = 50,
                    SourceColumn = "idSolicitud"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[10].Value = entSolicitud.idSolicitud_Compra;
                if (entSolicitud.observacion == null)
                {
                    entSolicitud.observacion = "";
                }
                parameter = new SqlParameter("@observacion", SqlDbType.VarChar)
                {
                    Size = 50,
                    SourceColumn = "@observacion"
                };
                SqlCommand local1 = command2;
                local1.Parameters.Add(parameter);
                local1.Parameters[11].Value = entSolicitud.observacion;
                if (entSolicitud.comentarioRechazo == null)
                    entSolicitud.comentarioRechazo = "";
                parameter = new SqlParameter("@comentarioRechazo", SqlDbType.VarChar)
                {
                    Size = 50,
                    SourceColumn = "comentarioRechazo"
                };
                SqlCommand local2 = local1;
                local2.Parameters.Add(parameter);
                local2.Parameters[12].Value = entSolicitud.comentarioRechazo;
                parameter = new SqlParameter("@familia", SqlDbType.VarChar)
                {
                    Size = 150,
                    SourceColumn = "familia"
                };
                local2.Parameters.Add(parameter);
                local2.Parameters[13].Value = entSolicitud.familia;
                local2.ExecuteNonQuery();
                num = Convert.ToInt32(local2.Parameters["@idSolicitud_Compra"].Value);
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

        private bod_SolicitudCompra ReadEntityTraeListadoSolicitud(object[] obj)
        {
            this.entSolicitudCompra = new bod_SolicitudCompra();
            if (obj[0].GetType() != typeof(DBNull))
            {
                this.entSolicitudCompra.idSolicitud_Compra = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                this.entSolicitudCompra.numSolicitud = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                this.entSolicitudCompra.descripcion = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                this.entSolicitudCompra.estado = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                this.entSolicitudCompra.fechaAprobacion = obj[4].ToString();
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                this.entSolicitudCompra.fechaEmision = obj[5].ToString();
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                this.entSolicitudCompra.idbodega = Convert.ToInt32(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                this.entSolicitudCompra.tipoSolicitud = Convert.ToInt32(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                this.entSolicitudCompra.UsuarioAprobador = Convert.ToInt32(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                this.entSolicitudCompra.usuario = obj[9].ToString();
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                this.entSolicitudCompra.bodega = obj[10].ToString();
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                this.entSolicitudCompra.estadodes = obj[11].ToString();
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                this.entSolicitudCompra.tipoDes = obj[12].ToString();
            }
            if (obj[13].GetType() != typeof(DBNull))
            {
                this.entSolicitudCompra.idUsuario = Convert.ToInt32(obj[13].ToString());
            }
            try
            {
                if (obj[14].GetType() != typeof(DBNull))
                {
                    this.entSolicitudCompra.observacion = obj[14].ToString();
                }
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            try
            {
                if (obj[15].GetType() != typeof(DBNull))
                {
                    this.entSolicitudCompra.codBodega = Convert.ToInt32(obj[15].ToString());
                }
            }
            catch (Exception)
            {
            }
            if (obj[0x10].GetType() != typeof(DBNull))
            {
                this.entSolicitudCompra.familia = obj[0x10].ToString();
            }
            return this.entSolicitudCompra;
        }
    }
}

