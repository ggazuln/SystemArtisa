namespace Datos
{
    using Entidades;
    using System;
    using System.Configuration;
    using System.Data;
    using System.Data.SqlClient;

    public class mant_prod_productoDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;
        private mant_prod_producto entProducto;

        public void acturalizarUbicacion(string ubicacion, string codi, int idbodega)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            try
            {
                SqlCommand command1 = new SqlCommand("Bod_ActualizaUbicacionProd", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@codigo", SqlDbType.VarChar)
                {
                    SourceColumn = "codigo"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = codi;
                parameter = new SqlParameter("@ubicacion", SqlDbType.VarChar)
                {
                    SourceColumn = "ubicacion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = ubicacion;
                parameter = new SqlParameter("@idbodega", SqlDbType.Int)
                {
                    SourceColumn = "idbodega"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = idbodega;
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

        public mant_prod_producto BuscarbyCodigoProducto(string Codigo, string idbodega, string tipoProducto)
        {
            this.entProducto = new mant_prod_producto();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_get_Bit_ProductoByCodigo", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@codigo", Codigo);
                command1.Parameters.Add(parameter);
                parameter = new SqlParameter("@idbodega", idbodega);
                SqlCommand command2 = command1;
                command2.Parameters.Add(parameter);
                parameter = new SqlParameter("@tipoProducto", tipoProducto);
                command2.Parameters.Add(parameter);
                SqlDataReader reader = command2.ExecuteReader();
                while (reader.Read())
                {
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    this.entProducto = ReadEntityProducto(values);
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
            return this.entProducto;
        }

        public mant_prod_producto BuscarbyidProducto(int idProducto)
        {
            this.entProducto = new mant_prod_producto();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_get_Bit_ProductoByidProducto", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idProducto", idProducto);
                command1.Parameters.Add(parameter);
                SqlDataReader reader = command1.ExecuteReader();
                while (reader.Read())
                {
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    this.entProducto = ReadEntityProducto(values);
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
            return this.entProducto;
        }

        public void IngresoaBodega(decimal ValorUnitario, int Entrada, string Codigo, int iddetalle, int idingreso, int idproducto, string descripcion, int idbodega)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_IngresoStock", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@valU", SqlDbType.Decimal);
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = ValorUnitario;
                parameter = new SqlParameter("@ent", SqlDbType.Int)
                {
                    Size = 13
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = Entrada;
                parameter = new SqlParameter("@cod", SqlDbType.VarChar)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = Codigo;
                parameter = new SqlParameter("@idetalle", SqlDbType.Int)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = iddetalle;
                parameter = new SqlParameter("@idbodega", SqlDbType.Int)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = idbodega;
                parameter = new SqlParameter("@idingreso", SqlDbType.Int)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = idingreso;
                parameter = new SqlParameter("@idproducto", SqlDbType.Int)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = idproducto;
                parameter = new SqlParameter("@descripcion", SqlDbType.VarChar)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = descripcion;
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

        public string InsUpDateProducto(mant_prod_producto entProducto)
        {
            string str;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            try
            {
                SqlCommand command1 = new SqlCommand("Mant_InsUpProducto", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@alertastock", SqlDbType.Int)
                {
                    SourceColumn = "alertastock"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entProducto.alertastock;
                parameter = new SqlParameter("@cantidad", SqlDbType.Int)
                {
                    SourceColumn = "cantidad"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entProducto.cantidad;
                parameter = new SqlParameter("@codigo", SqlDbType.VarChar)
                {
                    SourceColumn = "codigo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entProducto.codigo;
                parameter = new SqlParameter("@codigoFamilia", SqlDbType.VarChar)
                {
                    SourceColumn = "codigoFamilia"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entProducto.codigoFamilia;
                parameter = new SqlParameter("@costo", SqlDbType.Decimal)
                {
                    SourceColumn = "costo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entProducto.costo;
                parameter = new SqlParameter("@descripcion", SqlDbType.VarChar)
                {
                    SourceColumn = "descripcion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entProducto.descripcion;
                parameter = new SqlParameter("@descripcionFamilia", SqlDbType.VarChar)
                {
                    SourceColumn = "descripcionFamilia"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entProducto.descripcionFamilia;
                parameter = new SqlParameter("@enbodega", SqlDbType.Int)
                {
                    SourceColumn = "enbodega"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = entProducto.enbodega;
                parameter = new SqlParameter("@estado", SqlDbType.Bit)
                {
                    SourceColumn = "estado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = entProducto.estado;
                parameter = new SqlParameter("@idbodega", SqlDbType.Int)
                {
                    SourceColumn = "idbodega"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[9].Value = entProducto.idbodega;
                parameter = new SqlParameter("@idProducto", SqlDbType.Int)
                {
                    SourceColumn = "idProducto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[10].Value = entProducto.idProducto;
                parameter = new SqlParameter("@precio_unitario", SqlDbType.Decimal)
                {
                    SourceColumn = "precio_unitario"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[11].Value = entProducto.precio_unitario;
                parameter = new SqlParameter("@stockminimo", SqlDbType.Int)
                {
                    SourceColumn = "stockminimo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[12].Value = entProducto.stockminimo;
                parameter = new SqlParameter("@SubFamilia", SqlDbType.VarChar)
                {
                    SourceColumn = "SubFamilia"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[13].Value = entProducto.SubFamilia;
                parameter = new SqlParameter("@TipoProducto", SqlDbType.VarChar)
                {
                    SourceColumn = "TipoProducto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[14].Value = entProducto.TipoProdicto;
                parameter = new SqlParameter("@saldo", SqlDbType.Int)
                {
                    SourceColumn = "saldo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[15].Value = entProducto.saldo;
                parameter = new SqlParameter("@id", SqlDbType.Int)
                {
                    SourceColumn = "id"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x10].Direction = ParameterDirection.Output;
                command2.Parameters[0x10].Value = entProducto.idProducto;
                parameter = new SqlParameter("@ubicacion", SqlDbType.VarChar)
                {
                    SourceColumn = "ubicacion"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x11].Value = entProducto.ubicacion;
                parameter = new SqlParameter("@ubicacionME", SqlDbType.VarChar)
                {
                    SourceColumn = "ubicacionME"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x12].Value = entProducto.ubicacionME;
                parameter = new SqlParameter("@alternativo", SqlDbType.VarChar)
                {
                    SourceColumn = "alternativo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x13].Value = entProducto.Alternativo;
                parameter = new SqlParameter("@idusuario", SqlDbType.VarChar)
                {
                    SourceColumn = "isusuario"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[20].Value = entProducto.usuario;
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

        public DataTable ObtenerInventarioProducto(string codigo, string alerta, string idbodega)
        {
            DataTable dataTable = new DataTable("Tbl_Producto");
            string[] textArray1 = new string[11];
            textArray1[0] = "SELECT descripcionfamilia, subfamilia as clasificacion , tipoProducto, [codigo],[descripcion], [cantidad], [stockminimo],precio_unitario, alertastock, Ubicacion, isnull(codAlternativo,'') as 'Cod Alternativo'   FROM [Tbl_Producto] WHERE (codigo = '";
            textArray1[1] = codigo;
            textArray1[2] = "' or '";
            textArray1[3] = codigo;
            textArray1[4] = "' = ' ') AND (alertastock = '";
            textArray1[5] = alerta;
            textArray1[6] = "' or '";
            textArray1[7] = alerta;
            textArray1[8] = "' = 0 )  and codigofamilia <> '006' and idbodega ='";
            textArray1[9] = idbodega;
            textArray1[10] = "'";
            SqlDataAdapter adapter1 = new SqlDataAdapter(string.Concat(textArray1), cadenaConexion);
            adapter1.Fill(dataTable);
            adapter1.Dispose();
            return dataTable;
        }

        public DataTable ObtenerLibrodeCompra(string desde, string hasta, string bodega, string proveedor, string factura, string rut)
        {
            DataTable table;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                DataTable table1 = new DataTable();
                connection.Open();
                SqlCommand command1 = new SqlCommand("LibrodeCompraExcel", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@desde", SqlDbType.VarChar);
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = desde;
                parameter = new SqlParameter("@hasta", SqlDbType.VarChar);
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = hasta;
                parameter = new SqlParameter("@idproveedor", SqlDbType.VarChar)
                {
                    Size = 13
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = proveedor;
                parameter = new SqlParameter("@documento", SqlDbType.VarChar)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = factura;
                parameter = new SqlParameter("@idbodega", SqlDbType.VarChar)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = bodega;
                parameter = new SqlParameter("RUT", SqlDbType.VarChar)
                {
                    Size = 20
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = rut;
                using (SqlDataReader reader = command2.ExecuteReader())
                {
                    DataTable table2 = new DataTable();
                    table2.Load(reader);
                    table = table2;
                }
            }
            catch (Exception)
            {
                table = null;
            }
            finally
            {
                connection.Close();
            }
            return table;
        }

        public DataTable ObtenerStockProducto(string codigo, string alerta, string idbodega, string familia)
        {
            DataTable table;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                DataTable table1 = new DataTable();
                connection.Open();
                SqlCommand command1 = new SqlCommand("bod_get_Bit_BitacoraMin2", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@codigo", SqlDbType.VarChar);
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = codigo;
                parameter = new SqlParameter("@codigoFamilia", SqlDbType.VarChar);
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = familia;
                parameter = new SqlParameter("@idbodega", SqlDbType.VarChar)
                {
                    Size = 13
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = idbodega;
                parameter = new SqlParameter("@checkStock", SqlDbType.VarChar)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = alerta;
                using (SqlDataReader reader = command2.ExecuteReader())
                {
                    DataTable table2 = new DataTable();
                    table2.Load(reader);
                    table = table2;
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
            return table;
        }

        private static mant_prod_producto ReadEntityProducto(object[] obj)
        {
            mant_prod_producto _producto = new mant_prod_producto();
            if (obj[0].GetType() != typeof(DBNull))
            {
                _producto.idProducto = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                _producto.descripcion = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                _producto.cantidad = Convert.ToInt32(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                _producto.stockminimo = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                _producto.codigo = obj[4].ToString();
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                _producto.enbodega = Convert.ToInt32(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                _producto.estado = Convert.ToBoolean(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                _producto.codigoFamilia = obj[7].ToString();
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                _producto.descripcionFamilia = obj[8].ToString();
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                _producto.saldo = Convert.ToInt32(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                _producto.alertastock = Convert.ToBoolean(obj[10].ToString());
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                _producto.precio_unitario = Convert.ToDecimal(obj[11].ToString());
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                _producto.costo = Convert.ToDecimal(obj[12].ToString());
            }
            try
            {
                if (obj[13].GetType() != typeof(DBNull))
                {
                    _producto.fechaAlerta = Convert.ToDateTime(obj[13].ToString());
                }
            }
            catch
            {
                _producto.fechaAlerta = DateTime.Now;
            }
            if (obj[14].GetType() != typeof(DBNull))
            {
                _producto.idbodega = Convert.ToInt32(obj[14].ToString());
            }
            if (obj[15].GetType() != typeof(DBNull))
            {
                _producto.TipoProdicto = obj[15].ToString();
            }
            if (obj[0x10].GetType() != typeof(DBNull))
            {
                _producto.SubFamilia = obj[0x10].ToString();
            }
            if (obj[0x11].GetType() != typeof(DBNull))
            {
                _producto.ubicacion = obj[0x11].ToString();
            }
            if (obj[0x12].GetType() != typeof(DBNull))
            {
                _producto.ubicacionME = obj[0x12].ToString();
            }
            if (obj[0x13].GetType() != typeof(DBNull))
            {
                _producto.Alternativo = obj[0x13].ToString();
            }
            return _producto;
        }

        public void RebajarStockBodega(decimal ValorUnitario, int salida, string Codigo, int idCentroCosto, int iddetalle, int idsalida, int idproducto, string descripcion, int idbodega, int reintento )
        {

            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_RebajaStock", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@valU", SqlDbType.Decimal);
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = ValorUnitario;
                parameter = new SqlParameter("@salida", SqlDbType.Int)
                {
                    Size = 13
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = salida;
                parameter = new SqlParameter("@cod", SqlDbType.VarChar)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = Codigo;
                parameter = new SqlParameter("@idetalle", SqlDbType.Int)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = iddetalle;
                parameter = new SqlParameter("@idbodega", SqlDbType.Int)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = idbodega;
                parameter = new SqlParameter("@idsalida", SqlDbType.Int)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = idsalida;
                parameter = new SqlParameter("@idproducto", SqlDbType.Int)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = idproducto;
                parameter = new SqlParameter("@descripcion", SqlDbType.VarChar)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = descripcion;
                parameter = new SqlParameter("@idcentrocosto", SqlDbType.Int)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = idCentroCosto;
                command2.ExecuteNonQuery();
            }
            catch (Exception exception1)
            {
                if (reintento == 0)
                    RebajarStockBodega(ValorUnitario, salida, Codigo, idCentroCosto, iddetalle, idsalida, idproducto, descripcion, idbodega, 1);
                 else
                    throw exception1;
            }
            finally
            {
                connection.Close();
            }
        }

        public DataTable ReporteEPP(string fechaEmision, string fechaEmision2, string codigo, string idcentrocosto, string idbodega)
        {
            DataTable table;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                DataTable table1 = new DataTable();
                connection.Open();
                SqlCommand command1 = new SqlCommand("ReporteInventarioEPP", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@fechaEmision", SqlDbType.VarChar);
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = fechaEmision;
                parameter = new SqlParameter("@fechaEmision2", SqlDbType.VarChar);
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = fechaEmision2;
                parameter = new SqlParameter("@codigo", SqlDbType.VarChar)
                {
                    Size = 13
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = codigo;
                parameter = new SqlParameter("@idbodega", SqlDbType.VarChar)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = idbodega.Trim();
                parameter = new SqlParameter("@idpersonal", SqlDbType.VarChar)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = idcentrocosto.Trim();
                using (SqlDataReader reader = command2.ExecuteReader())
                {
                    DataTable table2 = new DataTable();
                    table2.Load(reader);
                    table = table2;
                }
            }
            catch (Exception)
            {
                table = null;
            }
            finally
            {
                connection.Close();
            }
            return table;
        }

        public DataTable ReporteInventario(string desde, string hasta, string codigo, string idbodega, string familia, string inventario)
        {
            DataTable table;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                DataTable table1 = new DataTable();
                connection.Open();
                SqlCommand command1 = new SqlCommand("ReporteInventario", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@desde", SqlDbType.VarChar);
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = desde;
                parameter = new SqlParameter("@hasta", SqlDbType.VarChar);
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = hasta;
                parameter = new SqlParameter("@codigo", SqlDbType.VarChar)
                {
                    Size = 13
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = codigo;
                parameter = new SqlParameter("@idbodega", SqlDbType.VarChar)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = idbodega;
                parameter = new SqlParameter("@familia", SqlDbType.VarChar)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = familia;
                parameter = new SqlParameter("@inventario", SqlDbType.VarChar)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = inventario;
                using (SqlDataReader reader = command2.ExecuteReader())
                {
                    DataTable table2 = new DataTable();
                    table2.Load(reader);
                    table = table2;
                }
            }
            catch (Exception)
            {
                table = null;
            }
            finally
            {
                connection.Close();
            }
            return table;
        }


        public DataTable ReporteInventarioCC(string fechaEmision, string fechaEmision2, string codigo, string idcentrocosto, string idbodega, string tipo, string familia)
        {
            DataTable table = new DataTable();

            using (SqlConnection connection = new SqlConnection(cadenaConexion))
            {
                try
                {
                    using (SqlCommand command = new SqlCommand("ReporteInventarioCC", connection))
                    {
                        // Configuración del comando
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandTimeout = 60; // Aumentar tiempo de espera si es necesario

                        // Parámetros del procedimiento
                        command.Parameters.AddWithValue("@fechaEmision", fechaEmision ?? "");
                        command.Parameters.AddWithValue("@fechaEmision2", fechaEmision2 ?? "");
                        command.Parameters.AddWithValue("@codigo", codigo ?? "");
                        command.Parameters.AddWithValue("@idbodega", idbodega ?? "");
                        command.Parameters.AddWithValue("@idCentroCosto", idcentrocosto ?? "");
                        command.Parameters.AddWithValue("@tipo", tipo ?? "");
                        command.Parameters.AddWithValue("@desfamilia", familia ?? "");

                        // Abrir conexión
                        connection.Open();

                        // Ejecutar y cargar resultados
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            table.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Opcional: registrar el error
                    // Console.WriteLine("Error: " + ex.Message);
                    table = null;
                }
            }
            return table;
        }

                public DataTable ReporteInventarioSinMov(string fechaEmision, string fechaEmision2, string familia)
        {
            DataTable table;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                DataTable table1 = new DataTable();
                connection.Open();
                SqlCommand command1 = new SqlCommand("ReporteInventarioSinMovi", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@fechaEmision", SqlDbType.VarChar);
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = fechaEmision;
                parameter = new SqlParameter("@fechaEmision2", SqlDbType.VarChar);
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = fechaEmision2;
                parameter = new SqlParameter("@familia", SqlDbType.VarChar)
                {
                    Size = 50
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = familia;
                using (SqlDataReader reader = command2.ExecuteReader())
                {
                    DataTable table2 = new DataTable();
                    table2.Load(reader);
                    table = table2;
                }
            }
            catch (Exception)
            {
                table = null;
            }
            finally
            {
                connection.Close();
            }
            return table;
        }

        public DataTable ReporteOrdenCompraNoCompletas(string txtFechaEmision, string txtFechaEmision2, string dropFamilias)
        {
            throw new NotImplementedException();
        }
    }
}

