namespace Datos
{
    using Entidades;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class AsignarAsientoDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public static void AsignarAsiento(string QR, string numviaje, string asiento, string temperatura, string patente, string conductor)
        {
            SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bus_AsignarAsiento", connection);
                command1.CommandType = CommandType.StoredProcedure;
                command1.Parameters.Add(new SqlParameter("@patente", SqlDbType.VarChar, 50, "patente"));
                command1.Parameters[0].Value = patente;
                command1.Parameters.Add(new SqlParameter("@numviaje", SqlDbType.VarChar, 50, "numviaje"));
                command1.Parameters[1].Value = numviaje;
                command1.Parameters.Add(new SqlParameter("@QR", SqlDbType.VarChar, 200, "qr"));
                command1.Parameters[2].Value = QR;
                command1.Parameters.Add(new SqlParameter("@conductor", SqlDbType.VarChar, 50, "conductor"));
                command1.Parameters[3].Value = conductor;
                command1.Parameters.Add(new SqlParameter("@asiento", SqlDbType.VarChar, 50, "asiento"));
                command1.Parameters[4].Value = asiento;
                command1.Parameters.Add(new SqlParameter("@temperatura", SqlDbType.VarChar, 50, "temperatura"));
                command1.Parameters[5].Value = temperatura;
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

        public static void CancelarViaje(object id)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bus_CancelarViaje", connection);
                command1.CommandType = CommandType.StoredProcedure;
                command1.Parameters.Add(new SqlParameter("@numviaje", SqlDbType.VarChar, 50, "numviaje"));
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

        public static IList<EntBus> CargaAsientos(string patente, int numviaje)
        {
            IList<EntBus> list2;
            List<EntBus> list = new List<EntBus>();
            EntBus item = new EntBus();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bus_get_Asientos", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@patente", SqlDbType.VarChar, 50, "patente"));
            command1.Parameters[0].Value = patente;
            command1.Parameters.Add(new SqlParameter("@numviaje", SqlDbType.Int, 50, "numviaje"));
            command1.Parameters[1].Value = numviaje;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        reader.Close();
                        list2 = list;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    item = ReadEntityTraeDatosBus(values);
                    list.Add(item);
                }
            }
            catch (Exception)
            {
                connection.Close();
                list2 = list;
            }
            finally
            {
                connection.Close();
            }
            return list2;
        }

        public static void CerrarViaje(string numviaje)
        {
            List<EntBus> list1 = new List<EntBus>();
            EntBus bus1 = new EntBus();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bus_CerrarViaje", connection);
                command1.CommandType = CommandType.StoredProcedure;
                command1.Parameters.Add(new SqlParameter("@numviaje", SqlDbType.VarChar, 50, "numviaje"));
                command1.Parameters[0].Value = numviaje;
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

        public static void CrearViaje(string patente, string fecha, int id, string ruta, out int numviaje)
        {
            List<EntBus> list1 = new List<EntBus>();
            EntBus bus1 = new EntBus();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command = new SqlCommand("Bus_CrearViaje", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                command.Parameters.Add(new SqlParameter("@patente", SqlDbType.VarChar, 50, "patente"));
                command.Parameters[0].Value = patente;
                command.Parameters.Add(new SqlParameter("@fecha", SqlDbType.DateTime, 50, "fecha"));
                command.Parameters[1].Value = fecha;
                command.Parameters.Add(new SqlParameter("@id", SqlDbType.Int, 50, "id"));
                command.Parameters[2].Value = id;
                command.Parameters.Add(new SqlParameter("@ruta", SqlDbType.VarChar, 50, "ruta"));
                command.Parameters[3].Value = ruta;
                command.Parameters.Add(new SqlParameter("@numviaje", SqlDbType.Int, 50, "numviaje"));
                command.Parameters[4].Direction = ParameterDirection.Output;
                command.Parameters[4].Value = 0;
                command.ExecuteNonQuery();
                numviaje = Convert.ToInt32(command.Parameters["@numviaje"].Value);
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

        private static EntBus ReadEntityTraeDatosBus(object[] obj)
        {
            EntBus bus = new EntBus();
            if (obj[0].GetType() != typeof(DBNull))
            {
                bus.M_id_bus = Convert.ToUInt16(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                bus.M_patente = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                bus.M_cantAsiento = Convert.ToInt32(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                bus.M_asiento = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                bus.M_estado = Convert.ToInt32(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                bus.M_asignado = Convert.ToInt32(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                bus.M_id_Viaje = Convert.ToInt32(obj[6].ToString());
            }
            return bus;
        }

        public static EntBus ViajeConductor(int id)
        {
            EntBus bus = new EntBus();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bus_ViajeConductor", connection);
                command1.CommandType = CommandType.StoredProcedure;
                command1.Parameters.Add(new SqlParameter("@id", SqlDbType.Int, 50, "id"));
                command1.Parameters[0].Value = id;
                DbDataReader reader = command1.ExecuteReader();
                while (true)
                {
                    if (!reader.Read())
                    {
                        reader.Close();
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    bus = ReadEntityTraeDatosBus(values);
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
            return bus;
        }
    }
}

