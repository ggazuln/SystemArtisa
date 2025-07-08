namespace Datos
{
    using Entidades;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class mant_prod_centroCostoDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;
        private mant_prod_centroCosto entCentroCosto;

        public mant_prod_centroCosto BucarbyId(int id)
        {
            mant_prod_centroCosto entCentroCosto;
            this.entCentroCosto = new mant_prod_centroCosto();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Mant_BuscarCentrodeCosto", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@id", SqlDbType.Int, 50, "id"));
            command1.Parameters[0].Value = id;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        entCentroCosto = this.entCentroCosto;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    this.entCentroCosto = this.ReadEntityCentroCosto(values);
                }
            }
            catch (Exception)
            {
                entCentroCosto = this.entCentroCosto;
            }
            finally
            {
                connection.Close();
                reader.Dispose();
            }
            return entCentroCosto;
        }

        internal mant_prod_centroCosto BucarbyId(int id, int idOt)
        {
            mant_prod_centroCosto entCentroCosto;
            this.entCentroCosto = new mant_prod_centroCosto();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Mant_BuscarCentrodeCostoOT", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@id", SqlDbType.Int, 50, "id"));
            command1.Parameters[0].Value = id;
            command1.Parameters.Add(new SqlParameter("@idOt", SqlDbType.Int, 50, "idOt"));
            command1.Parameters[1].Value = idOt;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        entCentroCosto = this.entCentroCosto;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    this.entCentroCosto = this.ReadEntityCentroCosto(values);
                }
            }
            catch (Exception)
            {
                entCentroCosto = this.entCentroCosto;
            }
            finally
            {
                connection.Close();
                reader.Dispose();
            }
            return entCentroCosto;
        }

        public mant_prod_centroCosto BucarCentroCostobyNombre(string centrocosto)
        {
            mant_prod_centroCosto entCentroCosto;
            this.entCentroCosto = new mant_prod_centroCosto();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Mant_BuscarCentrodeCostobyNombre", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@centrocosto", SqlDbType.VarChar, 200, "centrocosto"));
            command1.Parameters[0].Value = centrocosto;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        entCentroCosto = this.entCentroCosto;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    this.entCentroCosto = this.ReadEntityCentroCosto(values);
                }
            }
            catch (Exception)
            {
                entCentroCosto = this.entCentroCosto;
            }
            finally
            {
                connection.Close();
                reader.Dispose();
            }
            return entCentroCosto;
        }

        public mant_prod_centroCosto buscarCentroCostoTalle(int numSolicitud)
        {
            mant_prod_centroCosto entCentroCosto;
            this.entCentroCosto = new mant_prod_centroCosto();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Tall_bucarCentroCostoTalle", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@numsolicitud", SqlDbType.Int, 50, "numsolicitud"));
            command1.Parameters[0].Value = numSolicitud;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        entCentroCosto = this.entCentroCosto;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    this.entCentroCosto = this.ReadEntityCentroCosto(values);
                }
            }
            catch (Exception)
            {
                entCentroCosto = this.entCentroCosto;
            }
            finally
            {
                connection.Close();
                reader.Dispose();
            }
            return entCentroCosto;
        }

        public string insertupdate(mant_prod_centroCosto entCentroCosto)
        {
            string message;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            try
            {
                if (entCentroCosto.patente == null)
                    entCentroCosto.patente = entCentroCosto.nombre;
                SqlCommand command1 = new SqlCommand("Mant_InsUpCentroCosto", connection);
                command1.CommandType = CommandType.StoredProcedure;
                if (entCentroCosto.venPerCircula.ToShortDateString() == DateTime.MinValue.ToShortDateString())
                {
                    entCentroCosto.venPerCircula = DateTime.Today;
                }
                if (entCentroCosto.venRevTec.ToShortDateString() == DateTime.MinValue.ToShortDateString())
                {
                    entCentroCosto.venRevTec = DateTime.Today;
                }
                if (entCentroCosto.venSeguro.ToShortDateString() == DateTime.MinValue.ToShortDateString())
                {
                    entCentroCosto.venSeguro = DateTime.Today;
                }
                SqlParameter parameter = new SqlParameter("@nombre", SqlDbType.VarChar, 50)
                {
                    SourceColumn = "nombre"
                };
                SqlCommand local1 = command1;
                local1.Parameters.Add(parameter);
                local1.Parameters[0].Value = entCentroCosto.nombre;
                parameter = new SqlParameter("@codigo", SqlDbType.VarChar, 50)
                {
                    SourceColumn = "codigo"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[1].Value = entCentroCosto.codigo;
                parameter = new SqlParameter("@idbodega", SqlDbType.Int)
                {
                    SourceColumn = "idbodega"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[2].Value = entCentroCosto.idBodega;
                parameter = new SqlParameter("@estado", SqlDbType.Bit)
                {
                    SourceColumn = "estado"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[3].Value = entCentroCosto.estado;
                parameter = new SqlParameter("@kilometraje", SqlDbType.Decimal)
                {
                    SourceColumn = "kilometraje"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[4].Value = entCentroCosto.kilometraje;
                parameter = new SqlParameter("@tipo", SqlDbType.Int)
                {
                    SourceColumn = "tipo"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[5].Value = entCentroCosto.tipo;
                parameter = new SqlParameter("@numInterno", SqlDbType.VarChar, 50)
                {
                    SourceColumn = "numInterno"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[6].Value = entCentroCosto.numinterno;
                parameter = new SqlParameter("@numchasis", SqlDbType.VarChar, 50)
                {
                    SourceColumn = "numchasis"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[7].Value = entCentroCosto.numchasis;
                parameter = new SqlParameter("@patente", SqlDbType.VarChar, 50)
                {
                    SourceColumn = "patente"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[8].Value = entCentroCosto.patente;
                parameter = new SqlParameter("@tara", SqlDbType.VarChar, 50)
                {
                    SourceColumn = "tara"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[9].Value = entCentroCosto.tara;
                parameter = new SqlParameter("@padron", SqlDbType.VarChar, 50)
                {
                    SourceColumn = "padron"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[10].Value = entCentroCosto.padron;
                parameter = new SqlParameter("@barandas", SqlDbType.VarChar, 50)
                {
                    SourceColumn = "barandas"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[11].Value = entCentroCosto.barandas;
                parameter = new SqlParameter("@ano", SqlDbType.Int)
                {
                    SourceColumn = "ano"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[12].Value = entCentroCosto.ano;
                parameter = new SqlParameter("@modelo", SqlDbType.VarChar, 100)
                {
                    SourceColumn = "modelo"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[13].Value = entCentroCosto.modelo;
                parameter = new SqlParameter("@color", SqlDbType.VarChar, 100)
                {
                    SourceColumn = "color"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[14].Value = entCentroCosto.color;
                parameter = new SqlParameter("@idCentroCosto", SqlDbType.Int)
                {
                    SourceColumn = "idCentroCosto"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[15].Value = entCentroCosto.idCentroCosto;
                parameter = new SqlParameter("@venRevTec", SqlDbType.VarChar)
                {
                    SourceColumn = "venRevTec"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[0x10].Value = Convert.ToString(entCentroCosto.venRevTec);
                parameter = new SqlParameter("@venPerZeal", SqlDbType.VarChar)
                {
                    SourceColumn = "venPerZeal"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[0x11].Value = Convert.ToString(entCentroCosto.venPerCircula);
                parameter = new SqlParameter("@consigPropio", SqlDbType.Int)
                {
                    SourceColumn = "consigPropio"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[0x12].Value = entCentroCosto.consigPropio;
                parameter = new SqlParameter("@id", SqlDbType.Int)
                {
                    SourceColumn = "id"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[0x13].Direction = ParameterDirection.Output;
                local1.Parameters[0x13].Value = entCentroCosto.idCentroCosto;
                parameter = new SqlParameter("@marca", SqlDbType.VarChar)
                {
                    SourceColumn = "@marca"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[20].Value = entCentroCosto.marca;
                parameter = new SqlParameter("@venSeguro", SqlDbType.VarChar)
                {
                    SourceColumn = "@venSeguro"
                };
                local1.Parameters.Add(parameter);
                local1.Parameters[0x15].Value = Convert.ToString(entCentroCosto.venSeguro);
                local1.ExecuteNonQuery();
                message = local1.Parameters["@id"].Value.ToString();
            }
            catch (Exception exception1)
            {
                message = exception1.Message;
            }
            finally
            {
                connection.Close();
            }
            return message;
        }

        public int obtenCentroCostoBodega(string idbodega)
        {
            int num2;
            int num = 0;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("mant_ObtenIdBodegaCentroCosto", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@idbodega", SqlDbType.VarChar, 50, "idbodega"));
            command1.Parameters[0].Value = idbodega;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        num2 = num;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    num = Convert.ToInt32(values[0].ToString());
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
            return num2;
        }

        public IList<mant_prod_centroCosto> ObtenFaenas()
        {
            IList<mant_prod_centroCosto> list2;
            List<mant_prod_centroCosto> list = new List<mant_prod_centroCosto>();
            mant_prod_centroCosto item = new mant_prod_centroCosto();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_ObtenerListaFaenas", connection);
            command1.CommandType = CommandType.StoredProcedure;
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
                    item = this.ReadEntityTraeListadoFaena(values);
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

        public void ObternerIdCentroCostoText(out string camion, out string ramp, out string centroCosto, out string conductor, out string jefTaller, string cam, string rampla, string centCosto, string cond, string jefeTaller)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand("Mant_ObternerIdCentroCostoText", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                SqlParameter parameter = new SqlParameter("@rampla", SqlDbType.VarChar, 200)
                {
                    SourceColumn = "rampla"
                };
                command.Parameters.Add(parameter);
                command.Parameters[0].Direction = ParameterDirection.Output;
                command.Parameters[0].Value = 0;
                parameter = new SqlParameter("@camion", SqlDbType.VarChar, 200)
                {
                    SourceColumn = "camion"
                };
                command.Parameters.Add(parameter);
                command.Parameters[1].Direction = ParameterDirection.Output;
                command.Parameters[1].Value = 0;
                parameter = new SqlParameter("@centroCosto", SqlDbType.VarChar, 200)
                {
                    SourceColumn = "centroCosto"
                };
                command.Parameters.Add(parameter);
                command.Parameters[2].Direction = ParameterDirection.Output;
                command.Parameters[2].Value = 0;
                parameter = new SqlParameter("@cam", SqlDbType.VarChar, 200)
                {
                    SourceColumn = "cam"
                };
                command.Parameters.Add(parameter);
                command.Parameters[3].Value = cam;
                parameter = new SqlParameter("@ram", SqlDbType.VarChar, 200)
                {
                    SourceColumn = "ram"
                };
                command.Parameters.Add(parameter);
                command.Parameters[4].Value = rampla;
                parameter = new SqlParameter("@cetCosto", SqlDbType.VarChar, 200)
                {
                    SourceColumn = "cetCosto"
                };
                command.Parameters.Add(parameter);
                command.Parameters[5].Value = centCosto;
                parameter = new SqlParameter("@conductor", SqlDbType.VarChar, 250)
                {
                    SourceColumn = "conductor"
                };
                command.Parameters.Add(parameter);
                command.Parameters[6].Direction = ParameterDirection.Output;
                command.Parameters[6].Value = 0;
                parameter = new SqlParameter("@cond", SqlDbType.VarChar, 200)
                {
                    SourceColumn = "cond"
                };
                command.Parameters.Add(parameter);
                command.Parameters[7].Value = cond;
                parameter = new SqlParameter("@jefTaller", SqlDbType.VarChar, 250)
                {
                    SourceColumn = "jefTaller"
                };
                command.Parameters.Add(parameter);
                command.Parameters[8].Direction = ParameterDirection.Output;
                command.Parameters[8].Value = 0;
                parameter = new SqlParameter("@jefeTaller", SqlDbType.VarChar, 200)
                {
                    SourceColumn = "jefeTaller"
                };
                command.Parameters.Add(parameter);
                command.Parameters[9].Value = jefeTaller;
                command.ExecuteNonQuery();
                camion = command.Parameters["@camion"].Value.ToString();
                ramp = command.Parameters["@rampla"].Value.ToString();
                centroCosto = command.Parameters["@centroCosto"].Value.ToString();
                conductor = command.Parameters["@conductor"].Value.ToString();
                jefTaller = command.Parameters["@jefTaller"].Value.ToString();
                if (string.IsNullOrEmpty(camion))
                {
                    camion = "0";
                }
                if (string.IsNullOrEmpty(ramp))
                {
                    ramp = "0";
                }
                if (string.IsNullOrEmpty(centroCosto))
                {
                    centroCosto = "0";
                }
                if (string.IsNullOrEmpty(jefTaller))
                {
                    jefTaller = "0";
                }
                if (string.IsNullOrEmpty(conductor))
                {
                    conductor = "0";
                }
            }
            catch (Exception)
            {
                jefTaller = "0";
                conductor = "0";
                camion = "0";
                ramp = "0";
                centroCosto = "0";
            }
            finally
            {
                connection.Close();
            }
        }

        private mant_prod_centroCosto ReadEntityCentroCosto(object[] obj)
        {
            this.entCentroCosto = new mant_prod_centroCosto();
            if (obj[0].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.idCentroCosto = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.nombre = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.codigo = obj[2].ToString();
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.idBodega = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.estado = Convert.ToBoolean(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.kilometraje = Convert.ToInt32(Convert.ToDouble(obj[5].ToString()));
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.tipo = obj[6].ToString();
            }
            if (obj[7].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.numinterno = obj[7].ToString();
            }
            if (obj[8].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.numchasis = obj[8].ToString();
            }
            if (obj[9].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.patente = obj[9].ToString();
            }
            if (obj[10].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.tara = obj[10].ToString();
            }
            if (obj[11].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.padron = obj[11].ToString();
            }
            if (obj[12].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.barandas = obj[12].ToString();
            }
            if (obj[13].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.ano = Convert.ToInt32(obj[13].ToString());
            }
            if (obj[14].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.marca = obj[14].ToString();
            }
            if (obj[15].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.modelo = obj[15].ToString();
            }
            if (obj[0x10].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.color = obj[0x10].ToString();
            }
            if (obj[0x11].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.venRevTec = Convert.ToDateTime(obj[0x11].ToString());
            }
            if (obj[0x12].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.venPerCircula = Convert.ToDateTime(obj[0x12].ToString());
            }
            if (obj[0x13].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.consigPropio = Convert.ToInt16(obj[0x13].ToString());
            }
            if (obj[20].GetType() != typeof(DBNull))
            {
                this.entCentroCosto.venSeguro = Convert.ToDateTime(obj[20].ToString());
            }
            return this.entCentroCosto;
        }

        private mant_prod_centroCosto ReadEntityTraeListadoFaena(object[] obj)
        {
            mant_prod_centroCosto costo = new mant_prod_centroCosto();
            if (obj[0].GetType() != typeof(DBNull))
            {
                costo.idCentroCosto = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                costo.codigo = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                costo.nombre = obj[2].ToString();
            }
            return costo;
        }
    }
}

