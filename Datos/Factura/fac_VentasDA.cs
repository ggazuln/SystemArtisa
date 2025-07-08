namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class fac_VentasDa
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public DataTable BuscarDetalleComprobanteVenta(int idVenta)
        {
            DataTable dataTable = new DataTable("tbl_detalle_venta");
            new SqlDataAdapter("select b.Codigo 'C\x00f3digo' , b.descripcion  as 'Descripci\x00f3n', a.cantidad Cantidad, FORMAT(neto,'C','ES-CL')  as 'P.Unitario',  FORMAT((neto * a.cantidad),'C','ES-CL') Total   from tbl_detalle_Venta a inner join Tbl_Producto b on a.idproducto = b.idProducto where ventaid ='" + idVenta.ToString() + "'", cadenaConexion).Fill(dataTable);
            return dataTable;
        }

        public Ventas BuscarVentabyID(string numVenta)
        {
            Ventas ventas2;
            Ventas ventas = new Ventas();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Tall_ByscarVentabyID", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@numventa", SqlDbType.Int, 50, "numventa"));
            command1.Parameters[0].Value = numVenta;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        ventas2 = ventas;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    ventas = this.ReadEntityVenta(values);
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
            return ventas2;
        }

        public void eliminarDetalle(string id)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Fact_EliminaDetalle", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id", SqlDbType.VarChar)
                {
                    SourceColumn = "id"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = id;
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

        public string NuevoNumVenta()
        {
            string str;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Vent_NuevoNumVenta", connection);
                command1.CommandType = CommandType.StoredProcedure;
                str = command1.ExecuteScalar().ToString();
            }
            catch (Exception exception1)
            {
                connection.Close();
                throw exception1;
            }
            finally
            {
                connection.Close();
            }
            return str;
        }

        private Ventas ReadEntityVenta(object[] obj)
        {
            Ventas ventas = new Ventas();
            if (obj[0].GetType() != typeof(DBNull))
            {
                ventas.Mventa_id = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                ventas.MbodegaVenta = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                ventas.Mcliente_id = Convert.ToInt32(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                ventas.McreateUser = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                ventas.MDescripcion = obj[4].ToString();
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                ventas.Mestado = Convert.ToInt32(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                ventas.Mfecha_creacion = Convert.ToDateTime(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                ventas.Midbodega = Convert.ToInt32(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                ventas.MMetodo_pago = Convert.ToInt32(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                ventas.MtipoVenta = Convert.ToInt32(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                ventas.Mtotal = Convert.ToDecimal(obj[10].ToString());
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                ventas.Mtotal_descuento = Convert.ToDecimal(obj[11].ToString());
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                ventas.Mtotal_iva = Convert.ToDecimal(obj[12].ToString());
            }
            if (obj[13].GetType() != typeof(DBNull))
            {
                ventas.Mtotal_neto = Convert.ToDecimal(obj[13].ToString());
            }
            if (obj[14].GetType() != typeof(DBNull))
            {
                ventas.Mventa_no = obj[14].ToString();
            }
            return ventas;
        }

        public int updateSoloVenta(Ventas entVenta)
        {
            int num;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Fact_insUpdSoloVenta", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@ventaid", SqlDbType.Int)
                {
                    SourceColumn = "ventaid"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entVenta.Mventa_id;
                parameter = new SqlParameter("@idbodega", SqlDbType.Int)
                {
                    SourceColumn = "idbodega"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entVenta.Midbodega;
                parameter = new SqlParameter("@bodegaVenta", SqlDbType.Int)
                {
                    SourceColumn = "bodegaVenta"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entVenta.MbodegaVenta;
                parameter = new SqlParameter("@cliente_id", SqlDbType.Int)
                {
                    SourceColumn = "cliente_id"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entVenta.Mcliente_id;
                parameter = new SqlParameter("@user", SqlDbType.Int)
                {
                    SourceColumn = "user"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entVenta.McreateUser;
                parameter = new SqlParameter("@descripcion", SqlDbType.VarChar)
                {
                    SourceColumn = "descripcion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entVenta.MDescripcion;
                parameter = new SqlParameter("@estado", SqlDbType.VarChar)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entVenta.Mestado;
                parameter = new SqlParameter("@fechaCreacion", SqlDbType.DateTime)
                {
                    SourceColumn = "fechaCreacion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = entVenta.Mfecha_creacion;
                parameter = new SqlParameter("@tipoVenta", SqlDbType.Int)
                {
                    SourceColumn = "tipoVenta"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = entVenta.MtipoVenta;
                parameter = new SqlParameter("@totalneto", SqlDbType.Decimal)
                {
                    SourceColumn = "totalneto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[9].Value = entVenta.Mtotal_neto;
                parameter = new SqlParameter("@descuento", SqlDbType.Decimal)
                {
                    SourceColumn = "descuento"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[10].Value = entVenta.Mtotal_descuento;
                parameter = new SqlParameter("@totaliva", SqlDbType.Decimal)
                {
                    SourceColumn = "totaliva"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[11].Value = entVenta.Mtotal_iva;
                parameter = new SqlParameter("@totalVenta", SqlDbType.Decimal)
                {
                    SourceColumn = "totalVenta"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[12].Value = entVenta.Mtotal;
                parameter = new SqlParameter("@venta_no", SqlDbType.VarChar)
                {
                    SourceColumn = "venta_no"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[13].Value = entVenta.Mventa_no;
                parameter = new SqlParameter("@idVenta", SqlDbType.Int)
                {
                    SourceColumn = "idVenta"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[14].Direction = ParameterDirection.Output;
                command2.Parameters[14].Value = 0;
                command2.ExecuteNonQuery();
                num = Convert.ToInt32(command2.Parameters["@idVenta"].Value);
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

        public int updateVenta(Ventas entVenta)
        {
            int num;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Fact_insUpdVenta", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idDetalleVenta", SqlDbType.Int)
                {
                    SourceColumn = "idDetalleVenta"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entVenta.MdetalleVenta.MidDetalleVenta;
                parameter = new SqlParameter("@ventaid", SqlDbType.Int)
                {
                    SourceColumn = "ventaid"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entVenta.Mventa_id;
                parameter = new SqlParameter("@neto", SqlDbType.Decimal)
                {
                    SourceColumn = "neto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entVenta.MdetalleVenta.Mneto;
                parameter = new SqlParameter("@iva", SqlDbType.Decimal)
                {
                    SourceColumn = "iva"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entVenta.MdetalleVenta.Miva;
                parameter = new SqlParameter("@descuento", SqlDbType.Decimal)
                {
                    SourceColumn = "descuento"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entVenta.MdetalleVenta.Mdescuento;
                parameter = new SqlParameter("@porcentDescuento", SqlDbType.Int)
                {
                    SourceColumn = "porcentDescuento"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entVenta.MdetalleVenta.MporcentDescuento;
                parameter = new SqlParameter("@total", SqlDbType.Decimal)
                {
                    SourceColumn = "total"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entVenta.MdetalleVenta.Mtotal;
                parameter = new SqlParameter("@idproducto", SqlDbType.Int)
                {
                    SourceColumn = "idproducto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = entVenta.MdetalleVenta.Midproducto;
                parameter = new SqlParameter("@cantidad", SqlDbType.Int)
                {
                    SourceColumn = "cantidad"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = entVenta.MdetalleVenta.Mcantidad;
                parameter = new SqlParameter("@idbodega", SqlDbType.Int)
                {
                    SourceColumn = "idbodega"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[9].Value = entVenta.Midbodega;
                parameter = new SqlParameter("@codigo", SqlDbType.VarChar)
                {
                    SourceColumn = "codigo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[10].Value = entVenta.MdetalleVenta.Mcodigo;
                parameter = new SqlParameter("@bodegaVenta", SqlDbType.Int)
                {
                    SourceColumn = "bodegaVenta"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[11].Value = entVenta.MbodegaVenta;
                parameter = new SqlParameter("@cliente_id", SqlDbType.Int)
                {
                    SourceColumn = "cliente_id"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[12].Value = entVenta.Mcliente_id;
                parameter = new SqlParameter("@user", SqlDbType.Int)
                {
                    SourceColumn = "user"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[13].Value = entVenta.McreateUser;
                parameter = new SqlParameter("@descripcion", SqlDbType.VarChar)
                {
                    SourceColumn = "descripcion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[14].Value = entVenta.MDescripcion;
                parameter = new SqlParameter("@estado", SqlDbType.VarChar)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[15].Value = entVenta.Mestado;
                parameter = new SqlParameter("@fechaCreacion", SqlDbType.DateTime)
                {
                    SourceColumn = "fechaCreacion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x10].Value = entVenta.Mfecha_creacion;
                parameter = new SqlParameter("@tipoVenta", SqlDbType.Int)
                {
                    SourceColumn = "tipoVenta"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x11].Value = entVenta.MtipoVenta;
                parameter = new SqlParameter("@totalneto", SqlDbType.Decimal)
                {
                    SourceColumn = "totalneto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x12].Value = entVenta.Mtotal_neto;
                parameter = new SqlParameter("@totaliva", SqlDbType.Decimal)
                {
                    SourceColumn = "totaliva"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x13].Value = entVenta.Mtotal_iva;
                parameter = new SqlParameter("@totalVenta", SqlDbType.Decimal)
                {
                    SourceColumn = "totalVenta"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[20].Value = entVenta.Mtotal;
                parameter = new SqlParameter("@venta_no", SqlDbType.VarChar)
                {
                    SourceColumn = "venta_no"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x15].Value = entVenta.Mventa_no;
                parameter = new SqlParameter("@idVenta", SqlDbType.Int)
                {
                    SourceColumn = "idVenta"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x16].Direction = ParameterDirection.Output;
                command2.Parameters[0x16].Value = 0;
                parameter = new SqlParameter("@estadoDetalle", SqlDbType.VarChar)
                {
                    SourceColumn = "estadoDetalle"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x17].Value = 0;
                command2.ExecuteNonQuery();
                num = Convert.ToInt32(command2.Parameters["@idVenta"].Value);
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

