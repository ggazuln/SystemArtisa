namespace Datos
{
    using Entidades;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;

    public class bod_ingresoDetalleDA
    {
        private static string cadenaConexion = ConfigurationManager.ConnectionStrings["cnnBodega"].ConnectionString;

        public void Actualizar(bod_IngresoDetalle det)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_actualizarDetalleIngreso", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@Id", SqlDbType.Int)
                {
                    SourceColumn = "Id"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = det.Id;
                parameter = new SqlParameter("@idProducto", SqlDbType.Int)
                {
                    SourceColumn = "idProducto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = det.idProducto;
                parameter = new SqlParameter("@idIngreso", SqlDbType.Int)
                {
                    SourceColumn = "idIngreso"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = det.idIngreso;
                parameter = new SqlParameter("@idOC", SqlDbType.Int)
                {
                    SourceColumn = "idOC"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = det.idOC;
                parameter = new SqlParameter("@precioNeto", SqlDbType.Decimal)
                {
                    SourceColumn = "precioNeto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = det.precioNeto;
                parameter = new SqlParameter("@cantidadRecepcionada", SqlDbType.Int)
                {
                    SourceColumn = "cantidadRecepcionada"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = det.cantidadRecepcionada;
                parameter = new SqlParameter("@Total", SqlDbType.Decimal)
                {
                    SourceColumn = "Total"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[6].Value = det.Total;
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

        public void Borrar(int id)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_EliminarDetalleIngreso", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@Id", SqlDbType.Int)
                {
                    SourceColumn = "Id"
                };
                command1.Parameters.Add(parameter);
                command1.Parameters[0].Value = id;
                command1.ExecuteNonQuery();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
        }

        public bod_IngresoDetalle BuscarById(int id)
        {
            bod_IngresoDetalle detalle2;
            bod_IngresoDetalle detalle = new bod_IngresoDetalle();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_BuscarDetalleIngresobyiD", connection);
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
                        detalle2 = detalle;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    detalle = this.ReadEntityTraeListadoDetalleIngreso(values);
                }
            }
            catch (Exception)
            {
                detalle2 = detalle;
            }
            finally
            {
                connection.Close();
            }
            return detalle2;
        }

        public bod_IngresoDetalle BuscarByIds(int idingreso, int idoc, int idproducto)
        {
            bod_IngresoDetalle detalle2;
            bod_IngresoDetalle detalle = new bod_IngresoDetalle();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_BuscarDetalleIngreso", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@idingreso", SqlDbType.Int, 50, "idingreso"));
            command1.Parameters[0].Value = idingreso;
            command1.Parameters.Add(new SqlParameter("@idoc", SqlDbType.Int, 50, "idoc"));
            command1.Parameters[1].Value = idoc;
            command1.Parameters.Add(new SqlParameter("@idproducto", SqlDbType.Int, 50, "idproducto"));
            command1.Parameters[2].Value = idproducto;
            DbDataReader reader = command1.ExecuteReader();
            try
            {
                while (true)
                {
                    if (!reader.Read())
                    {
                        detalle2 = detalle;
                        break;
                    }
                    object[] values = new object[reader.FieldCount];
                    reader.GetValues(values);
                    detalle = this.ReadEntityTraeListadoDetalleIngreso(values);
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
            return detalle2;
        }

        public void Crear(bod_IngresoDetalle det)
        {
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_crearIngresoDetalle", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idProducto", SqlDbType.Int)
                {
                    SourceColumn = "idProducto"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = det.idProducto;
                parameter = new SqlParameter("@idIngreso", SqlDbType.Int)
                {
                    SourceColumn = "idIngreso"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = det.idIngreso;
                parameter = new SqlParameter("@idOC", SqlDbType.Int)
                {
                    SourceColumn = "idOC"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = det.idOC;
                parameter = new SqlParameter("@precioNeto", SqlDbType.Decimal)
                {
                    SourceColumn = "precioNeto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[3].Value = det.precioNeto;
                parameter = new SqlParameter("@cantidadRecepcionada", SqlDbType.Int)
                {
                    SourceColumn = "cantidadRecepcionada"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[4].Value = det.cantidadRecepcionada;
                parameter = new SqlParameter("@Total", SqlDbType.Decimal)
                {
                    SourceColumn = "Total"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[5].Value = det.Total;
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

        public bool ExisteProductoenINGDetByOC(int Ingreso, int idOC, int idProducto)
        {
            bool flag;
            SqlConnection connection = new SqlConnection(cadenaConexion);
            try
            {
                connection.Open();
                SqlCommand command1 = new SqlCommand("Bod_ExisteProductoenINGDetByOC", connection);
                command1.CommandType = CommandType.StoredProcedure;
                SqlParameter parameter = new SqlParameter("@idIngreso", SqlDbType.Int)
                {
                    SourceColumn = "idIngreso"
                };
                command1.Parameters.Add(parameter);
                SqlCommand command2 = command1;
                command2.Parameters[0].Value = Ingreso;
                parameter = new SqlParameter("@idOC", SqlDbType.Int)
                {
                    SourceColumn = "idOC"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[1].Value = idOC;
                parameter = new SqlParameter("@idProducto", SqlDbType.Int)
                {
                    SourceColumn = "idProducto"
                };
                command2.Parameters.Add(parameter);
                command2.Parameters[2].Value = idProducto;
                flag = Convert.ToInt32(command2.ExecuteScalar()) > 0;
            }
            catch (Exception)
            {
                flag = true;
            }
            finally
            {
                connection.Close();
            }
            return flag;
        }

        public IList<bod_IngresoDetalle> getListaDetalle(int idIngreso)
        {
            IList<bod_IngresoDetalle> list2;
            List<bod_IngresoDetalle> list = new List<bod_IngresoDetalle>();
            bod_IngresoDetalle item = new bod_IngresoDetalle();
            SqlConnection connection = new SqlConnection(cadenaConexion);
            connection.Open();
            SqlCommand command1 = new SqlCommand("Bod_ObtenerListaDetalleIngreso", connection);
            command1.CommandType = CommandType.StoredProcedure;
            command1.Parameters.Add(new SqlParameter("@idIngreso", SqlDbType.Int, 50, "idIngreso"));
            command1.Parameters[0].Value = idIngreso;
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
                    item = this.ReadEntityTraeListadoDetalleIngreso(values);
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

        private bod_IngresoDetalle ReadEntityTraeListadoDetalleIngreso(object[] obj)
        {
            bod_IngresoDetalle detalle = new bod_IngresoDetalle();
            if (obj[0].GetType() != typeof(DBNull))
            {
                detalle.Id = Convert.ToInt32(obj[0].ToString());
            }
            if (obj[1].GetType() != typeof(DBNull))
            {
                detalle.idProducto = Convert.ToInt32(obj[1].ToString());
            }
            if (obj[2].GetType() != typeof(DBNull))
            {
                detalle.idIngreso = Convert.ToInt32(obj[2].ToString());
            }
            if (obj[3].GetType() != typeof(DBNull))
            {
                detalle.idOC = Convert.ToInt32(obj[3].ToString());
            }
            if (obj[4].GetType() != typeof(DBNull))
            {
                detalle.precioNeto = Convert.ToDecimal(obj[4].ToString());
            }
            if (obj[5].GetType() != typeof(DBNull))
            {
                detalle.cantidadRecepcionada = Convert.ToInt32(obj[5].ToString());
            }
            if (obj[6].GetType() != typeof(DBNull))
            {
                detalle.Total = Convert.ToDecimal(obj[6].ToString());
            }
            return detalle;
        }
    }
}

