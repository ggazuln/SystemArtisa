namespace Datos
{
    using Entidades;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class tall_OrdenTrabajoDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;
        private tall_OrdenTrabajo entOt;
        private mant_prod_centroCostoDA CentroCostoDA;

        public void AbrirOrdenTrabajo(int trabajo)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("prod_AbrirOrdenTrabajo", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@trabajo", SqlDbType.Int)
                {
                    SourceColumn = "trabajo"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = trabajo;
                command1.ExecuteNonQuery();
            }
            catch (Exception exception)
            {
                throw new Exception("Se ha producido un error en el metodo AbrirOrdenTrabajo() ( " + exception.Message + " )", exception);
            }
            finally
            {
                connection.Close();
            }
        }

        public tall_OrdenTrabajo BucarbyId(int id)
        {
            tall_OrdenTrabajo entOt;
            this.entOt = new tall_OrdenTrabajo();
            this.entOt.EntRampla = new mant_prod_centroCosto();
            this.entOt.EntCamion = new mant_prod_centroCosto();
            this.CentroCostoDA = new mant_prod_centroCostoDA();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Tall_BuscarOTbyId", connection);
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
                        int idCentroCosto = 0;
                        if (this.entOt.CentroCosto != null)
                        {
                            idCentroCosto = this.entOt.CentroCosto.idCentroCosto;
                        }
                        this.entOt.CentroCosto = new mant_prod_centroCosto();
                        this.entOt.EntCamion = this.CentroCostoDA.BucarbyId(this.entOt.IdCamion, this.entOt.Id);
                        this.entOt.EntRampla = this.CentroCostoDA.BucarbyId(this.entOt.IdRampla, this.entOt.Id);
                        this.entOt.CentroCosto = this.CentroCostoDA.BucarbyId(idCentroCosto, this.entOt.Id);
                        entOt = this.entOt;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    this.entOt = this.ReadEntityCheck(values);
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
            return entOt;
        }

        public DataTable buscarProductoOT(string salida)
        {
            DataTable dataTable = new DataTable("Tbl_SalidaDetalle");
            new SqlDataAdapter("SELECT a.* FROM (SELECT distinct  tbl_salidadetalle.idSalida,Tbl_Producto.codigo,  tbl_salidadetalle.cantidad, c.numInterno +'/'+  c.patente as 'Centro de Costo',tbl_salidadetalle.detalleUso, Tbl_Producto.descripcion,b.observacion,tbl_salidadetalle.valor '$/U', tbl_salidadetalle.total ,ing.precioNeto '$ Ult Ingreso' FROM tbl_salidadetalle  INNER JOIN Tbl_Producto ON tbl_salidadetalle.idproducto = Tbl_Producto.idproducto inner JOIN [dbo].[tbl_detalleObservacion] b on b.idnumSolicitud = tbl_salidadetalle.idSalida INNER JOIN (select max(id) id, idnumSolicitud   from [tbl_detalleObservacion] group by idnumSolicitud) j ON j.id = b.id AND j.idnumSolicitud =  b.idnumSolicitud INNER JOIN Tbl_CentroCosto c ON b.IdCentroCosto = c.idCentroCosto left join tbl_ingresodetalle ing on ing.idproducto = tbl_producto.idproducto inner join (select idproducto, max(id) id from tbl_ingresodetalle group by idproducto) det on det.id = ing.id WHERE (b.numot=" + salida + ")    GROUP BY GROUPING SETS ( (tbl_salidadetalle.idSalida) ,(tbl_salidadetalle.idSalida, tbl_salidadetalle.cantidad, tbl_salidadetalle.detalleUso, Tbl_Producto.codigo,  Tbl_Producto.descripcion,c.numInterno +'/'+  c.patente, b.observacion,tbl_salidadetalle.valor , tbl_salidadetalle.total, ing.precioNeto))\t) a ORDER BY idSalida, (CASE WHEN a.codigo IS NULL THEN 'zzzzzz' ELSE a.codigo END)", cadenaConexion).Fill(dataTable);
            return dataTable;
        }

        public void eliminarTrabajo(int id)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Tall_EliminarTrabajo", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@id", SqlDbType.Int)
                {
                    SourceColumn = "id"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = id;
                command1.ExecuteNonQuery();
            }
            catch (Exception exception)
            {
                throw new Exception("Se ha producido un error en el metodo Tall_EliminarTrabajo() ( " + exception.Message + " )", exception);
            }
            finally
            {
                connection.Close();
            }
        }

        public IList<tall_OrdenTrabajo> getListadoOrdendeTrabajo(string desde, string hasta, string numOt, string tipoRequerimiento, string estado, string idcheck, string camion, string rampla, string centroCosto, int idbodega)
        {
            IList<tall_OrdenTrabajo> list2;
            List<tall_OrdenTrabajo> list = new List<tall_OrdenTrabajo>();
            this.entOt = new tall_OrdenTrabajo();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Tall_ListadoOrdendeTrabajo", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@desde", SqlDbType.VarChar, 50, "desde"));
            command1.Parameters[0].Value = desde;
            command1.Parameters.Add(new SqlParameter("@hasta", SqlDbType.VarChar, 50, "hasta"));
            command1.Parameters[1].Value = hasta;
            command1.Parameters.Add(new SqlParameter("@numOT", SqlDbType.VarChar, 50, "numOT"));
            command1.Parameters[2].Value = numOt;
            command1.Parameters.Add(new SqlParameter("@tipoRequerimiento", SqlDbType.Int, 50, "tipoRequerimiento"));
            command1.Parameters[3].Value = tipoRequerimiento;
            command1.Parameters.Add(new SqlParameter("@estado", SqlDbType.Int, 50, "estado"));
            command1.Parameters[4].Value = estado;
            command1.Parameters.Add(new SqlParameter("@idCheck", SqlDbType.VarChar, 50, "idCheck"));
            command1.Parameters[5].Value = idcheck;
            command1.Parameters.Add(new SqlParameter("@camion", SqlDbType.VarChar, 150, "camion"));
            command1.Parameters[6].Value = camion;
            command1.Parameters.Add(new SqlParameter("@rampla", SqlDbType.VarChar, 150, "rampla"));
            command1.Parameters[7].Value = rampla;
            command1.Parameters.Add(new SqlParameter("@centroCosto", SqlDbType.VarChar, 50, "centroCosto"));
            command1.Parameters[8].Value = centroCosto;
            command1.Parameters.Add(new SqlParameter("@idbodega", SqlDbType.Int, 50, "idbodega"));
            command1.Parameters[9].Value = idbodega;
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
                    this.entOt = ReadEntityTraeListadoOrdendeTrabajo(values);
                    list.Add(this.entOt);
                }
            }
            finally
            {
                connection.Close();
            }
            return list2;
        }

        public IList<tall_OrdenTrabajo> getListadoOrdendeTrabajoDet(string desde, string hasta, string numOt, string tipoRequerimiento, string estado, string idcheck, string camion, string rampla, string centroCosto, int idbodega)
        {
            IList<tall_OrdenTrabajo> list2;
            List<tall_OrdenTrabajo> list = new List<tall_OrdenTrabajo>();
            this.entOt = new tall_OrdenTrabajo();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Tall_ListadoOrdendeTrabajoDet", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@desde", SqlDbType.VarChar, 50, "desde"));
            command1.Parameters[0].Value = desde;
            command1.Parameters.Add(new SqlParameter("@hasta", SqlDbType.VarChar, 50, "hasta"));
            command1.Parameters[1].Value = hasta;
            command1.Parameters.Add(new SqlParameter("@numOT", SqlDbType.VarChar, 50, "numOT"));
            command1.Parameters[2].Value = numOt;
            command1.Parameters.Add(new SqlParameter("@tipoRequerimiento", SqlDbType.Int, 50, "tipoRequerimiento"));
            command1.Parameters[3].Value = tipoRequerimiento;
            command1.Parameters.Add(new SqlParameter("@estado", SqlDbType.Int, 50, "estado"));
            command1.Parameters[4].Value = estado;
            command1.Parameters.Add(new SqlParameter("@idCheck", SqlDbType.VarChar, 50, "idCheck"));
            command1.Parameters[5].Value = idcheck;
            command1.Parameters.Add(new SqlParameter("@camion", SqlDbType.VarChar, 150, "camion"));
            command1.Parameters[6].Value = camion;
            command1.Parameters.Add(new SqlParameter("@rampla", SqlDbType.VarChar, 150, "rampla"));
            command1.Parameters[7].Value = rampla;
            command1.Parameters.Add(new SqlParameter("@centroCosto", SqlDbType.VarChar, 50, "centroCosto"));
            command1.Parameters[8].Value = centroCosto;
            command1.Parameters.Add(new SqlParameter("@idbodega", SqlDbType.Int, 50, "idbodega"));
            command1.Parameters[9].Value = idbodega;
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
                    this.entOt = ReadEntityTraeListadoOrdendeTrabajoDet(values);
                    list.Add(this.entOt);
                }
            }
            finally
            {
                connection.Close();
            }
            return list2;
        }

        public void IngresoDescripcionTrabajo(string trabajo)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Tall_InsDescripcionTrabajo", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@trabajo", SqlDbType.VarChar)
                {
                    SourceColumn = "trabajo"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = trabajo;
                command1.ExecuteNonQuery();
            }
            catch (Exception exception)
            {
                throw new Exception("Se ha producido un error en el metodo InsUpCheckOrdenTramajo() ( " + exception.Message + " )", exception);
            }
            finally
            {
                connection.Close();
            }
        }

        public int InsUpCheckOrdenTrabajo(tall_OrdenTrabajo entOt)
        {
            int num;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand("Tall_InsUpCheckOrdenTrabajo", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter parameter = new SqlParameter("@idConductor", SqlDbType.Int)
                {
                    SourceColumn = "idConductor"
                };
                command.Parameters.Add(parameter);
                command.Parameters[0].Value = entOt.IdConductor;
                if (entOt.Id > 0)
                {
                    entOt.FechaIngreso = DateTime.Today.Date;
                }
                parameter = new SqlParameter("@fechaIngreso", SqlDbType.VarChar)
                {
                    SourceColumn = "fechaIngreso"
                };
                command.Parameters.Add(parameter);
                command.Parameters[1].Value = entOt.FechaIngreso;
                parameter = new SqlParameter("@idCamion", SqlDbType.Int)
                {
                    SourceColumn = "idCamion"
                };
                command.Parameters.Add(parameter);
                command.Parameters[2].Value = entOt.EntCamion.idCentroCosto;
                parameter = new SqlParameter("@idRampla", SqlDbType.Int)
                {
                    SourceColumn = "idRampla"
                };
                command.Parameters.Add(parameter);
                command.Parameters[3].Value = entOt.EntRampla.idCentroCosto;
                parameter = new SqlParameter("@idUserMecanico", SqlDbType.Int)
                {
                    SourceColumn = "idUserMecanico"
                };
                command.Parameters.Add(parameter);
                command.Parameters[4].Value = entOt.IdRealizadoPor;
                parameter = new SqlParameter("@idBodega", SqlDbType.Int)
                {
                    SourceColumn = "idBodega"
                };
                command.Parameters.Add(parameter);
                command.Parameters[5].Value = entOt.IdBodega;
                parameter = new SqlParameter("@IdCheck", SqlDbType.Int)
                {
                    SourceColumn = "IdCheck"
                };
                command.Parameters.Add(parameter);
                command.Parameters[6].Value = entOt.IdCheck;
                parameter = new SqlParameter("@idUserJefeTaller", SqlDbType.Int)
                {
                    SourceColumn = "idUserJefeTaller"
                };
                command.Parameters.Add(parameter);
                command.Parameters[7].Value = entOt.IdJefeTaller;
                parameter = new SqlParameter("@idUsuario", SqlDbType.Int)
                {
                    SourceColumn = "idUsuario"
                };
                command.Parameters.Add(parameter);
                command.Parameters[8].Value = entOt.IdUsuarioCreador;
                parameter = new SqlParameter("@Id", SqlDbType.Int)
                {
                    SourceColumn = "Id"
                };
                command.Parameters.Add(parameter);
                command.Parameters[9].Direction = ParameterDirection.Output;
                command.Parameters[9].Value = 0;
                parameter = new SqlParameter("@TipoRequerimiento", SqlDbType.Int)
                {
                    SourceColumn = "TipoRequerimiento"
                };
                command.Parameters.Add(parameter);
                command.Parameters[10].Value = entOt.TipoRequerimiento;
                parameter = new SqlParameter("@Estado", SqlDbType.Int)
                {
                    SourceColumn = "Estado"
                };
                command.Parameters.Add(parameter);
                command.Parameters[11].Value = entOt.Estado;
                parameter = new SqlParameter("@Llegada", SqlDbType.DateTime)
                {
                    SourceColumn = "Llegada"
                };
                command.Parameters.Add(parameter);
                command.Parameters[12].Value = entOt.Llegada;
                parameter = new SqlParameter("@Salida", SqlDbType.DateTime)
                {
                    SourceColumn = "Salida"
                };
                command.Parameters.Add(parameter);
                command.Parameters[13].Value = entOt.Salida;
                parameter = new SqlParameter("@kilometrajeC", SqlDbType.Decimal)
                {
                    SourceColumn = "kilometrajeC"
                };
                command.Parameters.Add(parameter);
                command.Parameters[14].Value = entOt.EntCamion.kilometraje;
                parameter = new SqlParameter("@kilometrajeR", SqlDbType.Decimal)
                {
                    SourceColumn = "kilometrajeR"
                };
                command.Parameters.Add(parameter);
                command.Parameters[15].Value = entOt.EntRampla.kilometraje;
                parameter = new SqlParameter("@TiempoEspera", SqlDbType.VarChar)
                {
                    SourceColumn = "TiempoEspera"
                };
                command.Parameters.Add(parameter);
                command.Parameters[16].Value = entOt.TiempoEspera;
                parameter = new SqlParameter("@idOt", SqlDbType.Int)
                {
                    SourceColumn = "idOt"
                };
                command.Parameters.Add(parameter);
                command.Parameters[17].Value = entOt.Id;
                parameter = new SqlParameter("@idCentroCosto", SqlDbType.Int)
                {
                    SourceColumn = "idCentroCosto "
                };
                command.Parameters.Add(parameter);
                command.Parameters[18].Value = (entOt.CentroCosto == null) ? 0 : entOt.CentroCosto.idCentroCosto;
                parameter = new SqlParameter("@fechaSalida", SqlDbType.VarChar)
                {
                    SourceColumn = "fechaSalida"
                };
                command.Parameters.Add(parameter);
                if (entOt.fechaSalida == null)
                    entOt.fechaSalida = entOt.FechaIngreso.ToString();
                command.Parameters[19].Value = entOt.fechaSalida;
                parameter = new SqlParameter("@TiempoEsperaReal", SqlDbType.VarChar)
                {
                    SourceColumn = "TiempoEsperaReal"
                };
                command.Parameters.Add(parameter);
                command.Parameters[20].Value = entOt.TiempoEsperaReal;
                parameter = new SqlParameter("@Tipo", SqlDbType.VarChar)
                {
                    SourceColumn = "Tipo"
                };
                command.Parameters.Add(parameter);
                command.Parameters[21].Value = entOt.Tipo;
                parameter = new SqlParameter("@clasificacion", SqlDbType.VarChar)
                {
                    SourceColumn = "clasificacion"
                };
                command.Parameters.Add(parameter);
                command.Parameters[22].Value = entOt.Clasificacion;
                parameter = new SqlParameter("@estadoEquipo", SqlDbType.Int)
                {
                    SourceColumn = "estadoEquipo"
                };
                command.Parameters.Add(parameter);
                command.Parameters[23].Value = entOt.estadoEquipo;
                parameter = new SqlParameter("@fechaIngresoReal", SqlDbType.VarChar)
                {
                    SourceColumn = "fechaIngresoReal"
                };
                command.Parameters.Add(parameter);
                if (entOt.fechaIngresoReal == null)
                    entOt.fechaIngresoReal = entOt.FechaIngreso.ToString();
                command.Parameters[24].Value = entOt.fechaIngresoReal;
                parameter = new SqlParameter("@MotivoEspera", SqlDbType.Int)
                {
                    SourceColumn = "MotivoEspera"
                };
                command.Parameters.Add(parameter);
                command.Parameters[25].Value = entOt.MotivoEspera;
                parameter = new SqlParameter("@horometro", SqlDbType.VarChar)
                {
                    SourceColumn = "horometro"
                };
                command.Parameters.Add(parameter);
                command.Parameters[26].Value = entOt.horometro;


                parameter = new SqlParameter("@OBSERVACION", SqlDbType.VarChar)
                {
                    SourceColumn = "OBSERVACION"
                };
                command.Parameters.Add(parameter);
                command.Parameters[27].Value = entOt.Observacion;


                command.ExecuteNonQuery();
                num = Convert.ToInt32(command.Parameters["@Id"].Value);
            }
            catch (Exception exception)
            {
                throw new Exception("Se ha producido un error en el metodo InsUpCheckOrdenTramajo() ( " + exception.Message + " )", exception);
            }
            finally
            {
                connection.Close();
            }
            return num;
        }

        private tall_OrdenTrabajo ReadEntityCheck(object[] obj)
        {
            this.entOt = new tall_OrdenTrabajo();
            if (obj[0].GetType() != typeof(DBNull))
            {
                this.entOt.IdConductor = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                this.entOt.IdCamion = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                this.entOt.FechaIngreso = Convert.ToDateTime(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                this.entOt.IdCheck = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                this.entOt.IdRampla = Convert.ToInt32(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                this.entOt.IdRealizadoPor = Convert.ToInt32(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                this.entOt.IdJefeTaller = Convert.ToInt32(obj[6].ToString());
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                this.entOt.IdBodega = Convert.ToInt32(obj[7].ToString());
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                this.entOt.IdUsuarioCreador = Convert.ToInt32(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                this.entOt.TipoRequerimiento = Convert.ToInt32(obj[9].ToString());
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                this.entOt.Id = Convert.ToInt32(obj[10].ToString());
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                this.entOt.Llegada = obj[11].ToString();
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                this.entOt.Salida = obj[12].ToString();
            }
            if (obj[13].GetType() != typeof(DBNull))
            {
                this.entOt.TiempoEspera = obj[13].ToString();
            }
            try
            {
                if (obj[14].GetType() != typeof(DBNull))
                {
                    this.entOt.Estado = Convert.ToInt32(obj[14].ToString());
                }
            }
            catch (Exception)
            {
            }
            if (obj[15].GetType() != typeof(DBNull))
            {
                this.entOt.kilometrajeCamion = Convert.ToInt32(Convert.ToDouble(obj[15].ToString())).ToString();
            }
            if (obj[0x10].GetType() != typeof(DBNull))
            {
                this.entOt.kilometrajeRampla = Convert.ToInt32(Convert.ToDouble(obj[0x10].ToString())).ToString();
            }
            if (obj[0x11].GetType() != typeof(DBNull))
            {
                this.entOt.ultimoKCamion = Convert.ToInt32(Convert.ToDouble(obj[0x11].ToString())).ToString();
            }
            if (obj[0x12].GetType() != typeof(DBNull))
            {
                this.entOt.ultimoKRampla = Convert.ToInt32(Convert.ToDouble(obj[0x12].ToString())).ToString();
            }
            if (obj[0x13].GetType() != typeof(DBNull))
            {
                this.entOt.CentroCosto = new mant_prod_centroCosto();
                this.entOt.CentroCosto.idCentroCosto = Convert.ToInt32(obj[0x13].ToString());
            }
            if (obj[20].GetType() != typeof(DBNull))
            {
                this.entOt.fechaSalida = Convert.ToDateTime(obj[20].ToString()).ToString();
            }
            if (obj[0x15].GetType() != typeof(DBNull))
            {
                this.entOt.usuarioCreador = obj[0x15].ToString();
            }
            if (obj[0x16].GetType() != typeof(DBNull))
            {
                this.entOt.Camion = obj[0x16].ToString();
            }
            if (obj[0x17].GetType() != typeof(DBNull))
            {
                this.entOt.Rampla = obj[0x17].ToString();
            }
            if (obj[0x18].GetType() != typeof(DBNull))
            {
                this.entOt.NombreConductor = obj[0x18].ToString();
            }
            if (obj[0x19].GetType() != typeof(DBNull))
            {
                this.entOt.NombreJefTaller = obj[0x19].ToString();
            }
            if (obj[0x1a].GetType() != typeof(DBNull))
            {
                this.entOt.TiempoEsperaReal = obj[0x1a].ToString();
            }
            try
            {
                if (obj[0x1b].GetType() != typeof(DBNull))
                {
                    this.entOt.Tipo = obj[0x1b].ToString();
                }
            }
            catch (Exception exception1)
            {
                throw exception1;
            }
            if (obj[0x1c].GetType() != typeof(DBNull))
            {
                this.entOt.Clasificacion = Convert.ToInt32(obj[0x1c].ToString());
            }
            if (obj[0x1d].GetType() != typeof(DBNull))
            {
                this.entOt.fechaIngresoReal = Convert.ToDateTime(obj[0x1d].ToString()).ToString();
            }
            if (obj[30].GetType() != typeof(DBNull))
            {
                this.entOt.estadoEquipo = Convert.ToInt32(obj[30].ToString());
            }
            if (obj[0x1f].GetType() != typeof(DBNull))
            {
                this.entOt.MotivoEspera = Convert.ToInt32(obj[0x1f].ToString());
            }
            if (obj[0x20].GetType() != typeof(DBNull))
            {
                this.entOt.horometro = obj[0x20].ToString();
            }
            if (obj[33].GetType() != typeof(DBNull))
            {
                this.entOt.Observacion = obj[33].ToString();
            }
            
            return this.entOt;
        }

        internal static tall_OrdenTrabajo ReadEntityTraeListadoOrdendeTrabajo(object[] obj)
        {
            tall_OrdenTrabajo trabajo = new tall_OrdenTrabajo
            {
                CentroCosto = new mant_prod_centroCosto()
            };
            if (obj[0].GetType() != typeof(DBNull))
            {
                trabajo.Id = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                trabajo.IdCheck = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                trabajo.Camion = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                trabajo.Rampla = obj[3].ToString();
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                trabajo.FechaIngreso = Convert.ToDateTime(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                trabajo.Bodega = obj[5].ToString();
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                trabajo.desEstado = obj[6].ToString();
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                trabajo.Tipo = obj[7].ToString();
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                trabajo.FechaCierre = Convert.ToDateTime(obj[8].ToString());
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                trabajo.CentroCosto.nombre = obj[9].ToString();
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                trabajo.NombreConductor = obj[10].ToString();
            }
            return trabajo;
        }

        internal static tall_OrdenTrabajo ReadEntityTraeListadoOrdendeTrabajoDet(object[] obj)
        {
            tall_OrdenTrabajo trabajo = new tall_OrdenTrabajo
            {
                CentroCosto = new mant_prod_centroCosto()
            };
            if (obj[0].GetType() != typeof(DBNull))
            {
                trabajo.Id = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                trabajo.Rampla = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                trabajo.Bodega = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                trabajo.desEstado = obj[3].ToString();
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                trabajo.Tipo = obj[4].ToString();
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                trabajo.NombreJefTaller = obj[5].ToString();
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                trabajo.Camion = obj[6].ToString();
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                trabajo.CentroCosto.nombre = obj[7].ToString();
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                trabajo.NombreConductor = obj[8].ToString();
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                trabajo.NombreRealizadoPor = obj[9].ToString();
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                trabajo.TiempoEsperaReal = obj[10].ToString();
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                trabajo.TiempoEspera = obj[11].ToString();
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                trabajo.CentroCosto.patente = obj[12].ToString();
            }
            return trabajo;
        }

        public string RevisarEstadoEquipos(string dropCamion, string dropRampla, string cmbCentroCosto, string idbodega)
        {
            string str2;
            string str = "";
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Tall_EstadoEquipos", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@camion", SqlDbType.VarChar, 50, "camion"));
            command1.Parameters[0].Value = dropCamion;
            command1.Parameters.Add(new SqlParameter("@rampla", SqlDbType.VarChar, 50, "rampla"));
            command1.Parameters[1].Value = dropRampla;
            command1.Parameters.Add(new SqlParameter("@centro", SqlDbType.VarChar, 50, "centro"));
            command1.Parameters[2].Value = cmbCentroCosto;
            command1.Parameters.Add(new SqlParameter("@idbodega", SqlDbType.VarChar, 50, "idbodega"));
            command1.Parameters[3].Value = idbodega;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        reader.Close();
                        str2 = str;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    str = values[0].ToString();
                }
            }
            catch (Exception)
            {
                connection.Close();
                str2 = str;
            }
            finally
            {
                connection.Close();
            }
            return str2;
        }
    }
}

