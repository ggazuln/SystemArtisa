namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class bod_detalleOrdenCompraDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;
        private bod_detalleOrdenCompra entDetalle = new bod_detalleOrdenCompra();

        public void Borrar(bod_detalleOrdenCompra entDetOrdenCompra)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            try
            {
                SqlCommand command1 = new SqlCommand("Bod_EliminarDetalleOrdenCompra", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@Id", SqlDbType.Int)
                {
                    SourceColumn = "Id"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = entDetOrdenCompra.Id;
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

        public bod_detalleOrdenCompra BuscarbyID(int idOCDet)
        {
            bod_detalleOrdenCompra entDetalle;
            this.entDetalle = new bod_detalleOrdenCompra();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_BuscarDetalleOrdenCompra", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int, 50, "Id"));
            command1.Parameters[0].Value = idOCDet;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        entDetalle = this.entDetalle;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    this.entDetalle = this.ReadEntityDetalleOrdenCompra(values);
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
            return entDetalle;
        }

        public bod_detalleOrdenCompra BuscarbyidProductoidOC(int idProducto, int idOC)
        {
            bod_detalleOrdenCompra entDetalle;
            this.entDetalle = new bod_detalleOrdenCompra();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_BuscarDetalleOCByProdOC", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@idproducto", SqlDbType.Int, 50, "idproducto"));
            command1.Parameters[0].Value = idProducto;
            command1.Parameters.Add(new SqlParameter("@idOC", SqlDbType.Int, 50, "idOC"));
            command1.Parameters[1].Value = idOC;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        entDetalle = this.entDetalle;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    this.entDetalle = this.ReadEntityDetalleOrdenCompra(values);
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
            return entDetalle;
        }

        public DataTable BuscarpdfbyidProductoidOC(int IdOrdenCompra, int imprimir, int idbodega)
        {
            DataTable dataTable = new DataTable("Tbl_DetalleOrdenCompra");
            string selectCommandText = "";
            selectCommandText = (imprimir != 0) ?
                  ("SELECT (Tbl_DetalleOrdenCompra.cantidadSolicitada - Tbl_DetalleOrdenCompra.candidadRecepcionada) as 'Cantidad',p1.codigo, p1.descripcion,isnull(p2.ubicacion, '') 'Ubicación',  o.idbodegadestino,Tbl_DetalleOrdenCompra.preciounitario as 'precio unitario', Tbl_DetalleOrdenCompra.total FROM     Tbl_DetalleOrdenCompra inner join tbl_ordencompra o on idoc = o.idordencompra  INNER JOIN Tbl_Producto p1ON Tbl_DetalleOrdenCompra.idProducto = p1.idProductoinner join tbl_producto p2 on p1.codigo = p2.codigo and p2.idbodega =" + idbodega.ToString() + " where candidadRecepcionada<> cantidadSolicitada and idoc '" + IdOrdenCompra.ToString() + "'")
                : ("SELECT Tbl_DetalleOrdenCompra.cantidadSolicitada as 'Cantidad', p1.codigo, p1.descripcion,isnull(p2.ubicacion,'') 'Ubicación' ,  Tbl_DetalleOrdenCompra.preciounitario as 'precio unitario', Tbl_DetalleOrdenCompra.total FROM     Tbl_DetalleOrdenCompra inner join tbl_ordencompra o on idoc = o.idordencompra INNER JOIN Tbl_Producto p1 ON Tbl_DetalleOrdenCompra.idProducto = p1.idProducto  inner join tbl_producto p2 on p1.codigo = p2.codigo and p2.idbodega = " + idbodega.ToString() + "   where idoc ='" + IdOrdenCompra.ToString() + "'");
            new SqlDataAdapter(selectCommandText, cadenaConexion).Fill(dataTable);
            return dataTable;
        }

        public void insupdateDetOrdenCompra(bod_detalleOrdenCompra entDetOrdenCompra)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            try
            {
                SqlCommand command1 = new SqlCommand("Bod_insupdateDetOrdenCompra", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idProducto", SqlDbType.Int)
                {
                    SourceColumn = "idProducto"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entDetOrdenCompra.idProducto;
                parameter = new SqlParameter("@idOC", SqlDbType.Int)
                {
                    SourceColumn = "idOC"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entDetOrdenCompra.idOC;
                parameter = new SqlParameter("@idSolicitud", SqlDbType.Int)
                {
                    SourceColumn = "idSolicitud"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entDetOrdenCompra.idSolicitud;
                parameter = new SqlParameter("@preciounitario", SqlDbType.Decimal)
                {
                    SourceColumn = "preciounitario"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entDetOrdenCompra.preciounitario;
                parameter = new SqlParameter("@precioneto", SqlDbType.Decimal)
                {
                    SourceColumn = "precioneto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entDetOrdenCompra.precioneto;
                parameter = new SqlParameter("@descuento", SqlDbType.Decimal)
                {
                    SourceColumn = "descuento"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entDetOrdenCompra.descuento;
                parameter = new SqlParameter("@iva", SqlDbType.Decimal)
                {
                    SourceColumn = "iva"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entDetOrdenCompra.iva;
                parameter = new SqlParameter("@total", SqlDbType.Decimal)
                {
                    SourceColumn = "total"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = entDetOrdenCompra.Subtotal;
                parameter = new SqlParameter("@estado", SqlDbType.Bit)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = entDetOrdenCompra.estado;
                parameter = new SqlParameter("@editar", SqlDbType.Bit)
                {
                    SourceColumn = "editar"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[9].Value = entDetOrdenCompra.editar;
                parameter = new SqlParameter("@cantidadSolicitada", SqlDbType.Int)
                {
                    SourceColumn = "cantidadSolicitada"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[10].Value = entDetOrdenCompra.cantidadSolicitada;
                parameter = new SqlParameter("@candidadRecepcionada", SqlDbType.Int)
                {
                    SourceColumn = "candidadRecepcionada"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[11].Value = entDetOrdenCompra.candidadRecepcionada;
                parameter = new SqlParameter("@id", SqlDbType.Int)
                {
                    SourceColumn = "@id"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[12].Value = entDetOrdenCompra.Id;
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

        private bod_detalleOrdenCompra ReadEntityDetalleOrdenCompra(object[] obj)
        {
            this.entDetalle = new bod_detalleOrdenCompra();
            if (obj[0].GetType() != typeof(DBNull))
            {
                this.entDetalle.Id = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                this.entDetalle.idProducto = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                this.entDetalle.idOC = Convert.ToInt32(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                this.entDetalle.idSolicitud = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                this.entDetalle.preciounitario = Convert.ToDecimal(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                this.entDetalle.precioneto = Convert.ToDecimal(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                this.entDetalle.descuento = Convert.ToDecimal(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                this.entDetalle.iva = Convert.ToDecimal(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                this.entDetalle.Subtotal = Convert.ToDecimal(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                this.entDetalle.estado = Convert.ToBoolean(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                this.entDetalle.editar = Convert.ToBoolean(obj[10].ToString());
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                this.entDetalle.cantidadSolicitada = Convert.ToInt32(obj[11].ToString());
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                this.entDetalle.candidadRecepcionada = Convert.ToInt32(obj[12].ToString());
            }
            return this.entDetalle;
        }
    }
}

