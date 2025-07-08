namespace Datos
{
    using Entidades;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class prod_det_trabajoDA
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

        public DataTable BuscarAdblueIdViajes(int idViaje)
        {
            DataTable dataTable = new DataTable("Tbl_Addblue");
            new SqlDataAdapter("SELECT [idAddBlue] as Carga,[ciudad] as ciudad,[fecha],[nroGuia],[litros],[valorXLitro],[total],[kms_inicial],[kms],[rendimiento]\tFROM [Tbl_Addblue]\tWHERE\t[idViaje] = '" + idViaje.ToString() + "'", cadenaConexion).Fill(dataTable);
            return dataTable;
        }

        public DataTable BuscarAddBluebyIdViajes(int idViaje)
        {
            DataTable dataTable = new DataTable("Tbl_DetalleOrdenCompra");
            new SqlDataAdapter(" SELECT    '' AS Carga, [ciudad] AS ciudad, [fecha] AS fecha, [nroGuia] AS 'N\x00b0 Guia',            [litros], [valorXLitro], [kms] AS KMS, [rendimiento] AS Rendimiento,            [idViaje] FROM       [dbo].[prod_det_orden_trabajo] a            LEFT JOIN[dbo].[Tbl_AddBlue] p ON a.id_orden_trabajo = p.idViaje WHERE      id_orden_trabajo = '" + idViaje.ToString() + "'", cadenaConexion).Fill(dataTable);
            return dataTable;
        }

        public prod_det_trabajo BuscarbyID(string id)
        {
            prod_det_trabajo _trabajo2;
            prod_det_trabajo _trabajo = new prod_det_trabajo();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("prod_get_DetOrdenTrabajobyID", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@id", SqlDbType.Int, 50, "id"));
            command1.Parameters[0].Value = Convert.ToInt32(id);
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        _trabajo2 = _trabajo;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    _trabajo = this.ReadEntityDetOT(values);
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
            return _trabajo2;
        }

        public DataTable BuscarDetGastosIdViajes(int idViaje)
        {
            DataTable dataTable = new DataTable("Tbl_Addblue");
            new SqlDataAdapter(" SELECT  [r].[descripcion] as detalle,        (CASE WHEN id_tipo_rendicion = '1' THEN 'Gasto' ELSE 'Deposito' END ) AS tipo,        (CASE WHEN[r].[deposito] <> 0 THEN[r].[deposito] ELSE[r].[gasto] END) AS monto FROM   [dbo].[Tbl_Rendiciones] r        INNER JOIN[dbo].[mant_prod_rendiciones] pr ON r.id_tipo_rendicion = pr.id WHERE  id_viaje = '" + idViaje.ToString() + "'", cadenaConexion).Fill(dataTable);
            return dataTable;
        }

        public List<DiasViaje> BuscarDiasFechaIdViajes(int idViaje)
        {
            DataTable dataTable = new DataTable("Tbl_Rendiciones");
            new SqlDataAdapter("SELECT DAY(fecha) AS dia, MONTH(fecha) as mes FROM Tbl_RendicionesFechas WHERE id_viaje = '" + idViaje.ToString() + "'", cadenaConexion).Fill(dataTable);
            List<DiasViaje> list = new List<DiasViaje>();
            foreach (DataRow row1 in dataTable.Rows)
            {
                int num = int.Parse(row1[0].ToString());
                int num2 = int.Parse(row1[1].ToString());
                DiasViaje item = new DiasViaje
                {
                    dia = num,
                    mes = num2
                };
                list.Add(item);
            }
            return list;
        }

        public DataTable BuscarOtrosGastosIdViajes(int idViaje)
        {
            DataTable dataTable = new DataTable("Tbl_Rendiciones");
            new SqlDataAdapter("SELECT  r.id_detalle, (CASE WHEN id_tipo_rendicion = '1' THEN 'Gasto' ELSE 'Deposito' END ) AS tipo_rendicion ,r.descripcion ,r.deposito ,r.gasto ,r.deposito - r.gasto as total\t  FROM\t   Tbl_Rendiciones r INNER JOIN mant_prod_rendiciones pr ON r.id_tipo_rendicion = pr.id\t  WHERE\t   id_viaje = '" + idViaje.ToString() + "'", cadenaConexion).Fill(dataTable);
            return dataTable;
        }

        public DataTable BuscarPetroleoIdViajes(int idViaje)
        {
            DataTable dataTable = new DataTable("Tbl_Petroleo");
            new SqlDataAdapter("SELECT [idPetroleo] as Carga,[ciudad] as ciudad,[fecha],[nroGuia],[litros],[valorXLitro],[total],[kms_inicial],[kms],[rendimiento]\tFROM\t[Tbl_Petroleo]\tWHERE\t[idViaje] = '" + idViaje.ToString() + "'", cadenaConexion).Fill(dataTable);
            return dataTable;
        }

        public DataTable BuscarPetroleosbyIdViajes(int idViaje)
        {
            DataTable dataTable = new DataTable("Tbl_DetalleOrdenCompra");
            new SqlDataAdapter(" SELECT    '' AS Carga, [ciudad] AS ciudad, [fecha] AS fecha, [nroGuia] AS 'N\x00b0 Guia',            [litros], [valorXLitro], [kms] AS KMS, [rendimiento] AS Rendimiento,            [idViaje] FROM       [dbo].[prod_det_orden_trabajo] a            LEFT JOIN[dbo].[Tbl_Petroleo] p ON a.id_orden_trabajo = p.idViaje WHERE      id_orden_trabajo = '" + idViaje.ToString() + "'", cadenaConexion).Fill(dataTable);
            return dataTable;
        }

        public DataTable BuscarViajesbyIdViajes(int idViaje)
        {
            DataTable dataTable = new DataTable("Tbl_DetalleOrdenCompra");
            new SqlDataAdapter("select d.razonSocial Cliente , [num_documento] 'N\x00b0 Doc' , b.descripcion as Carga , [cantidad] Kilos, c.descripcion as Ruta,  '' 'Salida' , cast( a.fecha_carga as Date) as 'Cargar', '' 'Descargado' FROM[dbo].[prod_det_orden_trabajo] a LEFT join dbo.pro_mant_productos b ON a.cod_producto = b.id LEFT JOIN dbo.mant_prod_rutas c ON c.id = a.id_ruta LEFT JOIN dbo.tbl_clientes d ON d.id = a.id_Cliente WHERE id_orden_trabajo = '" + idViaje.ToString() + "'", cadenaConexion).Fill(dataTable);
            return dataTable;
        }

        public void Eliminar(string id)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_eliminar_det_viaje", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id", SqlDbType.Int)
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

        public void eliminardetOrdenTrabajo(int idDetViaje)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_EliminardetOrdenTrabajo", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id", SqlDbType.Int)
                {
                    SourceColumn = "id"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = idDetViaje;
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

        public string insertupdatedetOrdenTrabajo(prod_det_trabajo entdetOt, int id)
        {
            string str;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_insertupdatedetOrdenTrabajo", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id", SqlDbType.Int)
                {
                    SourceColumn = "id"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Direction = ParameterDirection.Output;
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = entdetOt.id;
                parameter = new SqlParameter("@id_orden_trabajo", SqlDbType.Int)
                {
                    SourceColumn = "id_orden_trabajo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = entdetOt.id_orden_trabajo;
                parameter = new SqlParameter("@id_ruta", SqlDbType.Int)
                {
                    SourceColumn = "id_ruta"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = entdetOt.id_ruta;
                parameter = new SqlParameter("@kilometraje_estimado", SqlDbType.Int)
                {
                    SourceColumn = "kilometraje_estimado"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = entdetOt.kilometraje_estimado;
                parameter = new SqlParameter("@nota_carga", SqlDbType.VarChar)
                {
                    SourceColumn = "nota_carga"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = entdetOt.nota_carga;
                parameter = new SqlParameter("@num_documento", SqlDbType.VarChar)
                {
                    SourceColumn = "num_documento"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = entdetOt.num_documento;
                parameter = new SqlParameter("@tipo_carga", SqlDbType.Int)
                {
                    SourceColumn = "tipo_carga"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = entdetOt.tipo_carga;
                parameter = new SqlParameter("@tipo_documento", SqlDbType.Int)
                {
                    SourceColumn = "tipo_documento"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[7].Value = entdetOt.tipo_documento;
                parameter = new SqlParameter("@cantidad", SqlDbType.Int)
                {
                    SourceColumn = "cantidad"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[8].Value = entdetOt.cantidad;
                parameter = new SqlParameter("@cod_producto", SqlDbType.VarChar)
                {
                    SourceColumn = "cod_producto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[9].Value = entdetOt.cod_producto;
                parameter = new SqlParameter("@id_cliente", SqlDbType.VarChar)
                {
                    SourceColumn = "id_cliente"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[10].Value = entdetOt.id_cliente;
                parameter = new SqlParameter("@contacto_carga", SqlDbType.VarChar)
                {
                    SourceColumn = "contacto_carga"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[11].Value = entdetOt.contacto_carga;
                parameter = new SqlParameter("@emisor_documento", SqlDbType.VarChar)
                {
                    SourceColumn = "emisor_documento"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[12].Value = entdetOt.emisor_documento;
                parameter = new SqlParameter("@estado_viaje", SqlDbType.Int)
                {
                    SourceColumn = "estado_viaje"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[13].Value = entdetOt.estado_viaje;
                parameter = new SqlParameter("@fechaDoc", SqlDbType.DateTime)
                {
                    SourceColumn = "@fechaDoc"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[14].Value = entdetOt.fechaDoc;
                parameter = new SqlParameter("@id_registro", SqlDbType.Int)
                {
                    SourceColumn = "@id_registro"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[15].Value = entdetOt.id;
                parameter = new SqlParameter("@costo", SqlDbType.Decimal)
                {
                    SourceColumn = "@costo"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x10].Value = entdetOt.costoViaje;
                parameter = new SqlParameter("@fecha_carga", SqlDbType.DateTime)
                {
                    SourceColumn = "@fecha_carga"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x11].Value = entdetOt.fecha_carga;
                parameter = new SqlParameter("@fecha_descarga", SqlDbType.DateTime)
                {
                    SourceColumn = "@fecha_descarga"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x12].Value = entdetOt.fecha_descarga;
                parameter = new SqlParameter("@merma", SqlDbType.Int)
                {
                    SourceColumn = "@merma"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[0x13].Value = entdetOt.merma;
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

        private prod_det_trabajo ReadEntityDetOT(object[] obj)
        {
            prod_det_trabajo _trabajo = new prod_det_trabajo();
            if (obj[0].GetType() != typeof(DBNull))
            {
                _trabajo.id = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                _trabajo.cantidad = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                _trabajo.cod_producto = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                _trabajo.contacto_carga = obj[3].ToString();
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                _trabajo.emisor_documento = obj[4].ToString();
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                _trabajo.estado_viaje = Convert.ToInt32(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                _trabajo.fechaDoc = Convert.ToDateTime(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                _trabajo.id_cliente = obj[7].ToString();
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                _trabajo.id_orden_trabajo = Convert.ToInt32(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                _trabajo.id_ruta = Convert.ToInt32(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                _trabajo.kilometraje_estimado = Convert.ToInt32(obj[10].ToString());
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                _trabajo.nota_carga = obj[11].ToString();
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                _trabajo.num_documento = obj[12].ToString();
            }
            if (obj[13].GetType() != typeof(DBNull))
            {
                _trabajo.tipo_carga = Convert.ToInt32(obj[13].ToString());
            }
            if (obj[14].GetType() != typeof(DBNull))
            {
                _trabajo.tipo_documento = Convert.ToInt32(obj[14].ToString());
            }
            if (obj[15].GetType() != typeof(DBNull))
            {
                _trabajo.camion = obj[15].ToString();
            }
            if (obj[0x10].GetType() != typeof(DBNull))
            {
                _trabajo.remolque = obj[0x10].ToString();
            }
            if (obj[0x11].GetType() != typeof(DBNull))
            {
                _trabajo.conductor = obj[0x11].ToString();
            }
            if (obj[0x12].GetType() != typeof(DBNull))
            {
                _trabajo.producto = obj[0x12].ToString();
            }
            if (obj[0x13].GetType() != typeof(DBNull))
            {
                _trabajo.ruta = obj[0x13].ToString();
            }
            if (obj[20].GetType() != typeof(DBNull))
            {
                _trabajo.cliente = obj[20].ToString();
            }
            if (obj[0x15].GetType() != typeof(DBNull))
            {
                _trabajo.costoViaje = Convert.ToDecimal(obj[0x15].ToString());
            }
            if (obj[0x16].GetType() != typeof(DBNull))
            {
                _trabajo.fecha_carga = Convert.ToDateTime(obj[0x16].ToString());
            }
            if (obj[0x17].GetType() != typeof(DBNull))
            {
                _trabajo.fecha_descarga = Convert.ToDateTime(obj[0x17].ToString());
            }
            if (obj[0x18].GetType() != typeof(DBNull))
            {
                _trabajo.merma = obj[0x18].ToString();
            }
            return _trabajo;
        }
    }
}

