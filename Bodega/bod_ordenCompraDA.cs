using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
	public class bod_ordenCompraDA
	{
		private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

		public bod_ordenCompra BuscarbyID(int idOrdenCompra)
		{
			 	bod_ordenCompra result = new bod_ordenCompra();
			SqlConnection val = new SqlConnection(cadenaConexion);
			((DbConnection)(object)val).Open();
			SqlCommand val2 = new SqlCommand("Bod_BuscarOrdenCompraId", val);
			((DbCommand)val2).CommandType = CommandType.StoredProcedure;
			val2.Parameters.Add(new SqlParameter("@id", SqlDbType.Int, 50, "@id"));
			((DbParameter)(object)val2.Parameters[0]).Value = idOrdenCompra;
			DbDataReader dbDataReader = (DbDataReader)(object)val2.ExecuteReader();
			try
			{
				while (dbDataReader.Read())
				{
					object[] array = new object[dbDataReader.FieldCount];
					dbDataReader.GetValues(array);
					result = ReadentOrdenCompra(array);
				}
				return result;
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				((DbConnection)(object)val).Close();
				dbDataReader.Dispose();
			}
		}

		private bod_ordenCompra ReadentOrdenCompra(object[] obj)
		{
			bod_ordenCompra bod_ordenCompra = new bod_ordenCompra();
			if (obj[0].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.idOrdenCompra = Convert.ToInt32(obj[0].ToString());
			}
			if (obj[1].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.numSolicitud = obj[1].ToString();
			}
			if (obj[2].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.fechaEmision = obj[2].ToString();
			}
			if (obj[3].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.tipoOrdenCompra = Convert.ToInt32(obj[3].ToString());
			}
			if (obj[4].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.descripcion = obj[4].ToString();
			}
			if (obj[5].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.idUsuario = Convert.ToInt32(obj[5].ToString());
			}
			if (obj[6].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.idProveedor = Convert.ToInt32(obj[6].ToString());
			}
			if (obj[7].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.estado = Convert.ToInt32(obj[7].ToString());
			}
			if (obj[8].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.neto = Convert.ToDecimal(obj[8].ToString());
			}
			if (obj[9].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.descuento = Convert.ToDecimal(obj[9].ToString());
			}
			if (obj[10].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.porcentajedescuento = Convert.ToDecimal(obj[10].ToString());
			}
			if (obj[11].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.subtotal = Convert.ToDecimal(obj[11].ToString());
			}
			if (obj[12].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.iva = Convert.ToDecimal(obj[12].ToString());
			}
			if (obj[13].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.total = Convert.ToDecimal(obj[13].ToString());
			}
			if (obj[14].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.idbodega = Convert.ToInt32(obj[14].ToString());
			}
			if (obj[15].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.tipoDocumento = Convert.ToInt32(obj[15].ToString());
			}
			if (obj[16].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.fechaEnvio = Convert.ToDateTime(obj[16].ToString());
			}
			if (obj[17].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.idbodegaDestino = Convert.ToInt16(obj[17].ToString());
			}
			if (obj[18].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.idCentrocosto = obj[18].ToString();
			}
			try
			{
				if (obj[19].GetType() != typeof(DBNull))
				{
					bod_ordenCompra.firmaDigital = Convert.ToInt32(obj[19].ToString());
				}
				if (obj[20].GetType() != typeof(DBNull))
				{
					bod_ordenCompra.rechazo = obj[20].ToString();
				}
				if (obj[21].GetType() != typeof(DBNull))
				{
					bod_ordenCompra.user_aprobador = obj[21].ToString();
				}
				if (obj[22].GetType() != typeof(DBNull))
				{
					bod_ordenCompra.impuesto = Convert.ToDecimal(obj[22].ToString());
				}
				if (obj[23].GetType() != typeof(DBNull))
				{
					bod_ordenCompra.fechaFirma = Convert.ToDateTime(obj[23].ToString());
				}
				if (obj[24].GetType() != typeof(DBNull))
				{
					bod_ordenCompra.fechaAnulacion = Convert.ToDateTime(obj[24].ToString());
				}
				if (obj[25].GetType() != typeof(DBNull))
				{
					bod_ordenCompra.usuarioAnulacion = obj[25].ToString();
				}
				if (obj[26].GetType() != typeof(DBNull))
				{
					bod_ordenCompra.fechaPago = Convert.ToDateTime(obj[26].ToString());
				}
				if (obj[27].GetType() != typeof(DBNull))
				{
					bod_ordenCompra.pagadoPor = obj[27].ToString();
				}
				if (obj[28].GetType() != typeof(DBNull))
				{
					bod_ordenCompra.pdfNota = obj[28].ToString();
				}
				if (obj[29].GetType() != typeof(DBNull))
				{
					bod_ordenCompra.Archivo = obj[29].ToString();
				}
				try
				{
					if (obj[30].GetType() != typeof(DBNull))
					{
						bod_ordenCompra.netoActual = Convert.ToDecimal(obj[30].ToString());
						return bod_ordenCompra;
					}
					return bod_ordenCompra;
				}
				catch (Exception ex)
				{
					throw ex;
				}
			}
			catch (Exception ex2)
			{
				throw ex2;
			}
		}

		public void CierreAnticipado(bod_ordenCompra entOrdenCompra)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected O, but got Unknown
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Expected O, but got Unknown
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Expected O, but got Unknown
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Expected O, but got Unknown
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Expected O, but got Unknown
			SqlConnection val = new SqlConnection(cadenaConexion);
			try
			{
				((DbConnection)(object)val).Open();
				SqlCommand val2 = new SqlCommand("Bod_CierreAnticipadoOc", val);
				((DbCommand)val2).CommandType = CommandType.StoredProcedure;
				SqlParameter val3 = new SqlParameter("@idordencompra", SqlDbType.Int);
				((DbParameter)(object)val3).SourceColumn = "idordencompra";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[0]).Value = entOrdenCompra.idOrdenCompra;
				val3 = new SqlParameter("@usuario", SqlDbType.VarChar);
				((DbParameter)(object)val3).SourceColumn = "usuario";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[1]).Value = entOrdenCompra.usuario;
				val3 = new SqlParameter("@detalle", SqlDbType.VarChar);
				((DbParameter)(object)val3).SourceColumn = "detalle";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[2]).Value = entOrdenCompra.detalleCierre;
				val3 = new SqlParameter("@estado", SqlDbType.Int);
				((DbParameter)(object)val3).SourceColumn = "estado";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[3]).Value = entOrdenCompra.estado;
				((DbCommand)val2).ExecuteNonQuery();
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				((DbConnection)(object)val).Close();
			}
		}

		public string BuscarProveedor(int idProveedor)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected O, but got Unknown
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Expected O, but got Unknown
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			new mant_prod_rutas();
			SqlConnection val = new SqlConnection(cadenaConexion);
			((DbConnection)(object)val).Open();
			SqlCommand val2 = new SqlCommand("Bod_Get_Proveedor", val);
			((DbCommand)val2).CommandType = CommandType.StoredProcedure;
			val2.Parameters.Add(new SqlParameter("@idProveedor", SqlDbType.Int, 50, "id"));
			((DbParameter)(object)val2.Parameters[0]).Value = idProveedor;
			DbDataReader dbDataReader = (DbDataReader)(object)val2.ExecuteReader();
			string result = "";
			try
			{
				while (dbDataReader.Read())
				{
					object[] array = new object[dbDataReader.FieldCount];
					dbDataReader.GetValues(array);
					result = array[0].ToString();
				}
				return result;
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				((DbConnection)(object)val).Close();
				dbDataReader.Dispose();
			}
		}

		public void IngresarRechazo(string rechazo, string usuario, int idordencompra)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected O, but got Unknown
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Expected O, but got Unknown
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Expected O, but got Unknown
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Expected O, but got Unknown
			SqlConnection val = new SqlConnection(cadenaConexion);
			try
			{
				((DbConnection)(object)val).Open();
				SqlCommand val2 = new SqlCommand("Bod_ingresarRechazo", val);
				((DbCommand)val2).CommandType = CommandType.StoredProcedure;
				SqlParameter val3 = new SqlParameter("@idordencompra", SqlDbType.Int);
				((DbParameter)(object)val3).SourceColumn = "idordencompra";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[0]).Value = idordencompra;
				val3 = new SqlParameter("@usuario", SqlDbType.VarChar);
				((DbParameter)(object)val3).SourceColumn = "usuario";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[1]).Value = usuario;
				val3 = new SqlParameter("@rechazo", SqlDbType.VarChar);
				((DbParameter)(object)val3).SourceColumn = "rechazo";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[2]).Value = rechazo;
				((DbCommand)val2).ExecuteNonQuery();
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				((DbConnection)(object)val).Close();
			}
		}

		public DataTable Bod_ReporteMovimiento(int mes, int ano)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected O, but got Unknown
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Expected O, but got Unknown
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Expected O, but got Unknown
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			SqlConnection val = new SqlConnection(cadenaConexion);
			((DbConnection)(object)val).Open();
			SqlCommand val2 = new SqlCommand("Bod_ReporteMovimientoBodega", val);
			((DbCommand)val2).CommandType = CommandType.StoredProcedure;
			val2.Parameters.Add(new SqlParameter("@mes", SqlDbType.Int, 50, "mes"));
			((DbParameter)(object)val2.Parameters[0]).Value = mes;
			val2.Parameters.Add(new SqlParameter("@ano", SqlDbType.Int, 50, "ano"));
			((DbParameter)(object)val2.Parameters[1]).Value = ano;
			DbDataReader dbDataReader = (DbDataReader)(object)val2.ExecuteReader();
			DataTable dataTable = new DataTable();
			try
			{
				dataTable.Load(dbDataReader);
				return dataTable;
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				((DbConnection)(object)val).Close();
				dbDataReader.Dispose();
			}
		}

		public DataTable Bod_ReporteCompra(int mes, int idbodega, int ano)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected O, but got Unknown
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Expected O, but got Unknown
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Expected O, but got Unknown
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Expected O, but got Unknown
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			SqlConnection val = new SqlConnection(cadenaConexion);
			((DbConnection)(object)val).Open();
			SqlCommand val2 = new SqlCommand("Bod_ReporteCompra", val);
			((DbCommand)val2).CommandType = CommandType.StoredProcedure;
			val2.Parameters.Add(new SqlParameter("@mes", SqlDbType.Int, 50, "mes"));
			((DbParameter)(object)val2.Parameters[0]).Value = mes;
			val2.Parameters.Add(new SqlParameter("@idbodega", SqlDbType.Int, 50, "idbodega"));
			((DbParameter)(object)val2.Parameters[1]).Value = idbodega;
			val2.Parameters.Add(new SqlParameter("@ano", SqlDbType.Int, 50, "ano"));
			((DbParameter)(object)val2.Parameters[2]).Value = ano;
			DbDataReader dbDataReader = (DbDataReader)(object)val2.ExecuteReader();
			DataTable dataTable = new DataTable();
			try
			{
				dataTable.Load(dbDataReader);
				return dataTable;
			}
			catch (Exception)
			{
				return null;
			}
			finally
			{
				((DbConnection)(object)val).Close();
				dbDataReader.Dispose();
			}
		}

		public void FirmaDigital(int idorndenCompra, int estado, string user)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected O, but got Unknown
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Expected O, but got Unknown
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Expected O, but got Unknown
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Expected O, but got Unknown
			SqlConnection val = new SqlConnection(cadenaConexion);
			try
			{
				((DbConnection)(object)val).Open();
				SqlCommand val2 = new SqlCommand("Bod_FirmaDigitalOC", val);
				((DbCommand)val2).CommandType = CommandType.StoredProcedure;
				SqlParameter val3 = new SqlParameter("@idOrden_Compra", SqlDbType.VarChar);
				((DbParameter)(object)val3).Size = 50;
				((DbParameter)(object)val3).SourceColumn = "idOrden_Compra";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[0]).Value = idorndenCompra;
				val3 = new SqlParameter("@estado", SqlDbType.VarChar);
				((DbParameter)(object)val3).Size = 50;
				((DbParameter)(object)val3).SourceColumn = "estado";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[1]).Value = estado;
				val3 = new SqlParameter("@user", SqlDbType.VarChar);
				((DbParameter)(object)val3).Size = 100;
				((DbParameter)(object)val3).SourceColumn = "user";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[2]).Value = user;
				((DbCommand)val2).ExecuteNonQuery();
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				((DbConnection)(object)val).Close();
			}
		}

		public IList<bod_ordenCompra> getListadoOrdenCompra(string idbodega, string numOrdenCompra, string desde, string hasta, string numSolicitud, string tipoSolicitud, string estado, string solicitadoPor, int pagina, out int cantRegistros, int filas)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected O, but got Unknown
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected O, but got Unknown
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Expected O, but got Unknown
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Expected O, but got Unknown
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Expected O, but got Unknown
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Expected O, but got Unknown
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Expected O, but got Unknown
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Expected O, but got Unknown
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Expected O, but got Unknown
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Expected O, but got Unknown
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Expected O, but got Unknown
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0226: Expected O, but got Unknown
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Expected O, but got Unknown
			List<bod_ordenCompra> list = new List<bod_ordenCompra>();
			bod_ordenCompra bod_ordenCompra = new bod_ordenCompra();
			SqlConnection val = new SqlConnection(cadenaConexion);
			((DbConnection)(object)val).Open();
			SqlCommand val2 = new SqlCommand("Bod_get_Bit_ListaOrdenCompra", val);
			((DbCommand)(object)val2).CommandType = CommandType.StoredProcedure;
			val2.Parameters.Add(new SqlParameter("@desde", SqlDbType.VarChar, 50, "desde"));
			((DbParameter)(object)val2.Parameters[0]).Value = desde;
			val2.Parameters.Add(new SqlParameter("@hasta", SqlDbType.VarChar, 50, "hasta"));
			((DbParameter)(object)val2.Parameters[1]).Value = hasta;
			val2.Parameters.Add(new SqlParameter("@numSolicitud", SqlDbType.VarChar, 50, "numSolicitud"));
			((DbParameter)(object)val2.Parameters[2]).Value = numSolicitud;
			val2.Parameters.Add(new SqlParameter("@tipoSolicitud", SqlDbType.VarChar, 50, "tipoSolicitud"));
			((DbParameter)(object)val2.Parameters[3]).Value = tipoSolicitud;
			val2.Parameters.Add(new SqlParameter("@estado", SqlDbType.VarChar, 50, "estado"));
			((DbParameter)(object)val2.Parameters[4]).Value = estado;
			val2.Parameters.Add(new SqlParameter("@solicitadoPor", SqlDbType.VarChar, 50, "solicitadoPor"));
			((DbParameter)(object)val2.Parameters[5]).Value = solicitadoPor;
			val2.Parameters.Add(new SqlParameter("@numOrdenCompra", SqlDbType.VarChar, 50, "numOrdenCompra"));
			((DbParameter)(object)val2.Parameters[6]).Value = numOrdenCompra;
			val2.Parameters.Add(new SqlParameter("@pagina", SqlDbType.Int, 50, "pagina"));
			((DbParameter)(object)val2.Parameters[7]).Value = pagina;
			val2.Parameters.Add(new SqlParameter("@cantRegistros", SqlDbType.Int, 50, "cantRegistros"));
			((DbParameter)(object)val2.Parameters[8]).Direction = ParameterDirection.Output;
			((DbParameter)(object)val2.Parameters[8]).Value = 0;
			val2.Parameters.Add(new SqlParameter("@filas", SqlDbType.Int, 50, "filas"));
			((DbParameter)(object)val2.Parameters[9]).Value = filas;
			val2.Parameters.Add(new SqlParameter("@idbodega", SqlDbType.Int, 50, "idbodega"));
			((DbParameter)(object)val2.Parameters[10]).Value = idbodega;
			DbDataReader dbDataReader = (DbDataReader)(object)val2.ExecuteReader();
			try
			{
				while (dbDataReader.Read())
				{
					object[] array = new object[dbDataReader.FieldCount];
					dbDataReader.GetValues(array);
					bod_ordenCompra = ReadEntityTraeListadoOrdenCompra(array);
					list.Add(bod_ordenCompra);
				}
				dbDataReader.Close();
				cantRegistros = Convert.ToInt32(((DbParameter)(object)val2.Parameters[7]).Value);
				return list;
			}
			catch (Exception)
			{
				cantRegistros = 0;
				return list;
			}
			finally
			{
				((DbConnection)(object)val).Close();
			}
		}

		public void ActualizarOrdenCompra(int idordenCompra)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected O, but got Unknown
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Expected O, but got Unknown
			SqlConnection val = new SqlConnection(cadenaConexion);
			try
			{
				((DbConnection)(object)val).Open();
				SqlCommand val2 = new SqlCommand("Bod_actualizarOrdenCompra", val);
				((DbCommand)val2).CommandType = CommandType.StoredProcedure;
				SqlParameter val3 = new SqlParameter("@idOrden_Compra", SqlDbType.Int);
				((DbParameter)(object)val3).SourceColumn = "idOrden_Compra";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[0]).Value = idordenCompra;
				((DbCommand)val2).ExecuteNonQuery();
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				((DbConnection)(object)val).Close();
			}
		}

		private static bod_ordenCompra ReadEntityTraeListadoOrdenCompra(object[] obj)
		{
			bod_ordenCompra bod_ordenCompra = new bod_ordenCompra();
			if (obj[0].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.idOrdenCompra = Convert.ToInt32(obj[0].ToString());
			}
			if (obj[1].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.numFactura = obj[1].ToString();
			}
			if (obj[2].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.numSolicitud = obj[2].ToString();
			}
			if (obj[3].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.proveedor = obj[3].ToString();
			}
			if (obj[4].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.descripcion = obj[4].ToString();
			}
			if (obj[5].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.fechaEmision = obj[5].ToString();
			}
			if (obj[6].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.fechaIngreso = obj[6].ToString();
			}
			if (obj[7].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.usuario = obj[7].ToString();
			}
			if (obj[8].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.total = Convert.ToDecimal(obj[8].ToString());
			}
			if (obj[9].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.estadodes = obj[9].ToString();
			}
			if (obj[10].GetType() != typeof(DBNull))
			{
				bod_ordenCompra.bodegaDestino = obj[10].ToString();
			}
			return bod_ordenCompra;
		}

		public void insUpdOrdenCompra(out int idOrden, bod_ordenCompra entOrdenCompra)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Expected O, but got Unknown
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Expected O, but got Unknown
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Expected O, but got Unknown
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Expected O, but got Unknown
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Expected O, but got Unknown
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Expected O, but got Unknown
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Expected O, but got Unknown
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Expected O, but got Unknown
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Expected O, but got Unknown
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Expected O, but got Unknown
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Expected O, but got Unknown
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Expected O, but got Unknown
			//IL_034c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0352: Expected O, but got Unknown
			//IL_038d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0393: Expected O, but got Unknown
			//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d4: Expected O, but got Unknown
			//IL_040f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0415: Expected O, but got Unknown
			//IL_0450: Unknown result type (might be due to invalid IL or missing references)
			//IL_0456: Expected O, but got Unknown
			//IL_0492: Unknown result type (might be due to invalid IL or missing references)
			//IL_0498: Expected O, but got Unknown
			//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d4: Expected O, but got Unknown
			//IL_0523: Unknown result type (might be due to invalid IL or missing references)
			//IL_0529: Expected O, but got Unknown
			//IL_0573: Unknown result type (might be due to invalid IL or missing references)
			//IL_0579: Expected O, but got Unknown
			idOrden = 0;
			SqlConnection val = new SqlConnection(cadenaConexion);
			try
			{
				((DbConnection)(object)val).Open();
				SqlCommand val2 = new SqlCommand("Bod_insertUpdateOC", val);
				((DbCommand)(object)val2).CommandType = CommandType.StoredProcedure;
				SqlParameter val3 = new SqlParameter("@idOrden_Compra", SqlDbType.Int);
				((DbParameter)(object)val3).SourceColumn = "idOrden_Compra";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[0]).Direction = ParameterDirection.Output;
				((DbParameter)(object)val2.Parameters[0]).Value = 0;
				val3 = new SqlParameter("@numSolicitud", SqlDbType.VarChar);
				((DbParameter)(object)val3).Size = 50;
				((DbParameter)(object)val3).SourceColumn = "numSolicitud";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[1]).Value = entOrdenCompra.numSolicitud;
				val3 = new SqlParameter("@fechaEmision", SqlDbType.VarChar);
				((DbParameter)(object)val3).Size = 13;
				((DbParameter)(object)val3).SourceColumn = "fechaEmision";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[2]).Value = entOrdenCompra.fechaEmision;
				val3 = new SqlParameter("@tipoOrden", SqlDbType.Int);
				((DbParameter)(object)val3).SourceColumn = "tipoOrden";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[3]).Value = entOrdenCompra.tipoOrdenCompra;
				val3 = new SqlParameter("@descripcion", SqlDbType.VarChar);
				((DbParameter)(object)val3).Size = 200;
				((DbParameter)(object)val3).SourceColumn = "descripcion";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[4]).Value = entOrdenCompra.descripcion;
				val3 = new SqlParameter("@idUsuario", SqlDbType.Int);
				((DbParameter)(object)val3).SourceColumn = "idUsuario";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[5]).Value = entOrdenCompra.idUsuario;
				val3 = new SqlParameter("@estado", SqlDbType.Int);
				((DbParameter)(object)val3).SourceColumn = "estado";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[6]).Value = entOrdenCompra.estado;
				val3 = new SqlParameter("@idProveedor", SqlDbType.Int);
				((DbParameter)(object)val3).SourceColumn = "idProveedor";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[7]).Value = entOrdenCompra.idProveedor;
				val3 = new SqlParameter("@idbodega", SqlDbType.Int);
				((DbParameter)(object)val3).SourceColumn = "idbodega";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[8]).Value = entOrdenCompra.idbodega;
				val3 = new SqlParameter("@idOC", SqlDbType.Int);
				((DbParameter)(object)val3).SourceColumn = "idOC";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[9]).Value = entOrdenCompra.idOrdenCompra;
				val3 = new SqlParameter("@neto", SqlDbType.Decimal);
				((DbParameter)(object)val3).SourceColumn = "neto";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[10]).Value = entOrdenCompra.neto;
				val3 = new SqlParameter("@descuento", SqlDbType.Decimal);
				((DbParameter)(object)val3).SourceColumn = "descuento";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[11]).Value = entOrdenCompra.descuento;
				val3 = new SqlParameter("@porcentajedescuento", SqlDbType.Decimal);
				((DbParameter)(object)val3).SourceColumn = "porcentajedescuento";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[12]).Value = entOrdenCompra.porcentajedescuento;
				val3 = new SqlParameter("@subtotal", SqlDbType.Decimal);
				((DbParameter)(object)val3).SourceColumn = "subtotal";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[13]).Value = entOrdenCompra.subtotal;
				val3 = new SqlParameter("@iva", SqlDbType.Decimal);
				((DbParameter)(object)val3).SourceColumn = "iva";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[14]).Value = entOrdenCompra.iva;
				val3 = new SqlParameter("@total", SqlDbType.Decimal);
				((DbParameter)(object)val3).SourceColumn = "total";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[15]).Value = entOrdenCompra.total;
				val3 = new SqlParameter("@idbodegaDestino", SqlDbType.Int);
				((DbParameter)(object)val3).SourceColumn = "idbodegaDestino";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[16]).Value = entOrdenCompra.idbodegaDestino;
				val3 = new SqlParameter("@idCentroCosto", SqlDbType.VarChar);
				((DbParameter)(object)val3).SourceColumn = "idCentroCosto";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[17]).Value = entOrdenCompra.idCentrocosto;
				val3 = new SqlParameter("@impuesto", SqlDbType.Decimal);
				((DbParameter)(object)val3).SourceColumn = "impuesto";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[18]).Value = entOrdenCompra.impuesto;
				if (entOrdenCompra.pdfNota == null)
				{
					entOrdenCompra.pdfNota = "";
				}
				val3 = new SqlParameter("@notaPdf", SqlDbType.VarChar);
				((DbParameter)(object)val3).SourceColumn = "notaPdf";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[19]).Value = entOrdenCompra.pdfNota;
				if (entOrdenCompra.Archivo == null)
				{
					entOrdenCompra.Archivo = "";
				}
				val3 = new SqlParameter("@Archivo", SqlDbType.VarChar);
				((DbParameter)(object)val3).SourceColumn = "Archivo";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[20]).Value = entOrdenCompra.Archivo;
				((DbCommand)(object)val2).ExecuteNonQuery();
				idOrden = Convert.ToInt32(((DbParameter)(object)val2.Parameters["@idOrden_Compra"]).Value);
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				((DbConnection)(object)val).Close();
			}
		}

		public void EnviaAproveedor(string idordencompra)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected O, but got Unknown
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Expected O, but got Unknown
			SqlConnection val = new SqlConnection(cadenaConexion);
			try
			{
				((DbConnection)(object)val).Open();
				SqlCommand val2 = new SqlCommand("Bod_envioAproveedor", val);
				((DbCommand)val2).CommandType = CommandType.StoredProcedure;
				SqlParameter val3 = new SqlParameter("@idordencompra", SqlDbType.Int);
				((DbParameter)(object)val3).SourceColumn = "idordencompra";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[0]).Value = idordencompra;
				((DbCommand)val2).ExecuteNonQuery();
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				((DbConnection)(object)val).Close();
			}
		}

		public void ActualizaFechaEnvio(int id, string fecha, string usuario)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected O, but got Unknown
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Expected O, but got Unknown
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Expected O, but got Unknown
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Expected O, but got Unknown
			SqlConnection val = new SqlConnection(cadenaConexion);
			try
			{
				((DbConnection)(object)val).Open();
				SqlCommand val2 = new SqlCommand("Bod_envioAproveedorFecha", val);
				((DbCommand)val2).CommandType = CommandType.StoredProcedure;
				SqlParameter val3 = new SqlParameter("@idordencompra", SqlDbType.Int);
				((DbParameter)(object)val3).SourceColumn = "idordencompra";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[0]).Value = id;
				val3 = new SqlParameter("@fecha", SqlDbType.VarChar);
				((DbParameter)(object)val3).SourceColumn = "fecha";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[1]).Value = fecha;
				val3 = new SqlParameter("@usuario", SqlDbType.VarChar);
				((DbParameter)(object)val3).SourceColumn = "usuario";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[2]).Value = usuario;
				((DbCommand)val2).ExecuteNonQuery();
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				((DbConnection)(object)val).Close();
			}
		}

		public DataTable getListadoOrdenCompraDat(string idbodega, string numOrdenCompra, string desde, string hasta, string numSolicitud, string tipoSolicitud, string estado, string solicitadoPor, int pagina, out int cantRegistros, int filas)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected O, but got Unknown
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected O, but got Unknown
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected O, but got Unknown
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Expected O, but got Unknown
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Expected O, but got Unknown
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Expected O, but got Unknown
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Expected O, but got Unknown
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Expected O, but got Unknown
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Expected O, but got Unknown
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Expected O, but got Unknown
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Expected O, but got Unknown
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0246: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Expected O, but got Unknown
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			SqlConnection val = new SqlConnection(cadenaConexion);
			((DbConnection)(object)val).Open();
			SqlCommand val2 = new SqlCommand("Bod_get_Bit_ListaOrdenCompra", val);
			((DbCommand)val2).CommandType = CommandType.StoredProcedure;
			val2.Parameters.Add(new SqlParameter("@desde", SqlDbType.VarChar, 50, "desde"));
			((DbParameter)(object)val2.Parameters[0]).Value = desde;
			val2.Parameters.Add(new SqlParameter("@hasta", SqlDbType.VarChar, 50, "hasta"));
			((DbParameter)(object)val2.Parameters[1]).Value = hasta;
			val2.Parameters.Add(new SqlParameter("@numSolicitud", SqlDbType.VarChar, 50, "numSolicitud"));
			((DbParameter)(object)val2.Parameters[2]).Value = numSolicitud;
			val2.Parameters.Add(new SqlParameter("@tipoSolicitud", SqlDbType.VarChar, 50, "tipoSolicitud"));
			((DbParameter)(object)val2.Parameters[3]).Value = tipoSolicitud;
			val2.Parameters.Add(new SqlParameter("@estado", SqlDbType.VarChar, 50, "estado"));
			((DbParameter)(object)val2.Parameters[4]).Value = estado;
			val2.Parameters.Add(new SqlParameter("@solicitadoPor", SqlDbType.VarChar, 50, "solicitadoPor"));
			((DbParameter)(object)val2.Parameters[5]).Value = solicitadoPor;
			val2.Parameters.Add(new SqlParameter("@numOrdenCompra", SqlDbType.VarChar, 50, "numOrdenCompra"));
			((DbParameter)(object)val2.Parameters[6]).Value = numOrdenCompra;
			val2.Parameters.Add(new SqlParameter("@pagina", SqlDbType.Int, 50, "pagina"));
			((DbParameter)(object)val2.Parameters[7]).Value = pagina;
			val2.Parameters.Add(new SqlParameter("@cantRegistros", SqlDbType.Int, 50, "cantRegistros"));
			((DbParameter)(object)val2.Parameters[8]).Direction = ParameterDirection.Output;
			((DbParameter)(object)val2.Parameters[8]).Value = 0;
			val2.Parameters.Add(new SqlParameter("@filas", SqlDbType.Int, 50, "filas"));
			((DbParameter)(object)val2.Parameters[9]).Value = filas;
			val2.Parameters.Add(new SqlParameter("@idbodega", SqlDbType.Int, 50, "idbodega"));
			((DbParameter)(object)val2.Parameters[10]).Value = idbodega;
			DbDataReader dbDataReader = (DbDataReader)(object)val2.ExecuteReader();
			DataTable dataTable = new DataTable();
			cantRegistros = 0;
			try
			{
				dataTable.Load(dbDataReader);
				return dataTable;
			}
			catch (Exception)
			{
				return null;
			}
			finally
			{
				((DbConnection)(object)val).Close();
				dbDataReader.Dispose();
			}
		}

		public void CerrarOrdencompra(int idOc)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected O, but got Unknown
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected O, but got Unknown
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Expected O, but got Unknown
			SqlConnection val = new SqlConnection(cadenaConexion);
			try
			{
				((DbConnection)(object)val).Open();
				SqlCommand val2 = new SqlCommand("Bod_cerrarOrdencompra", val);
				((DbCommand)val2).CommandType = CommandType.StoredProcedure;
				SqlParameter val3 = new SqlParameter("@idOrden_Compra", SqlDbType.Int);
				((DbParameter)(object)val3).SourceColumn = "idOrden_Compra";
				val2.Parameters.Add(val3);
				((DbParameter)(object)val2.Parameters[0]).Value = idOc;
				((DbCommand)val2).ExecuteNonQuery();
			}
			catch (Exception)
			{
			}
			finally
			{
				((DbConnection)(object)val).Close();
			}
		}
	}
}
