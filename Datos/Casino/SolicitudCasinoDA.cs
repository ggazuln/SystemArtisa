namespace Datos
{
    using Entidades;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class SolicitudCasinoDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public static SolicitudCasino ObtenerSolicitudbyId(string user)
        {
            SolicitudCasino casino2;
            SolicitudCasino casino = new SolicitudCasino();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("buscar_MenuSolicitud", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@user", SqlDbType.VarChar, 50, "user"));
            command1.Parameters[0].Value = user;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        casino2 = casino;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    casino = ReadEntitySolicitudMenu(values);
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
            return casino2;
        }

        public static SolicitudCasino ReadEntitySolicitudMenu(object[] obj)
        {
            SolicitudCasino casino = new SolicitudCasino();
            if (obj[0].GetType() != typeof(DBNull))
            {
                casino.M_numsolicitud = Convert.ToUInt16(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                casino.M_id_usuario = Convert.ToUInt16(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                casino.M_FechaSolicitud = Convert.ToDateTime(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                casino.M_TipoMenu = obj[3].ToString();
            }
            return casino;
        }

        private static TipoMenu ReadEntityTraeListadoBotones(object[] obj)
        {
            TipoMenu menu = new TipoMenu();
            if (obj[0].GetType() != typeof(DBNull))
            {
                menu.M_Activosiempre = Convert.ToUInt16(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                menu.M_Descripcion = obj[1].ToString();
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                menu.M_Estado = Convert.ToInt32(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                menu.M_Faena = obj[3].ToString();
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                menu.M_Horainicio = Convert.ToDateTime(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                menu.M_Hortermino = Convert.ToDateTime(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                menu.M_idTipo = Convert.ToInt32(obj[6].ToString());
            }
            return menu;
        }

        public static SolicitudCasino SolicitudesHoy(int idbodega, int usuario)
        {
            SolicitudCasino casino2;
            SolicitudCasino casino = new SolicitudCasino();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Menu_SolicitudesHoy", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@idbodega", SqlDbType.Int, 50, "idbodega"));
            command1.Parameters[0].Value = idbodega;
            command1.Parameters.Add(new SqlParameter("@usuario", SqlDbType.Int, 50, "usuario"));
            command1.Parameters[1].Value = usuario;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        casino2 = casino;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    casino = ReadEntitySolicitudMenu(values);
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
            return casino2;
        }

        public static IList<TipoMenu> visualizacionBotones(int idbodega, int usuario)
        {
            IList<TipoMenu> list2;
            List<TipoMenu> list = new List<TipoMenu>();
            TipoMenu item = new TipoMenu();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Menu_get_Botones", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@idbodega", SqlDbType.Int, 50, "idbodega"));
            command1.Parameters[0].Value = idbodega;
            command1.Parameters.Add(new SqlParameter("@usuario", SqlDbType.Int, 50, "usuario"));
            command1.Parameters[1].Value = usuario;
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
                    item = ReadEntityTraeListadoBotones(values);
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
    }
}

