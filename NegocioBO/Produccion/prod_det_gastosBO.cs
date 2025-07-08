using Datos;
using Entidades;
using System;
using System.Collections.Generic;

namespace Negocio
{
    public class prod_det_gastosBO
    {
        private prod_detalle_gastosDA detGastosDA = new prod_detalle_gastosDA();

        public string insertupdateOrdenTrabajo(prod_detalle_gastos entGastos)
        {
            try
            {
                string result = detGastosDA.insertDetalleGastos(entGastos);
                detGastosDA.limpiarRendicionesFechas(entGastos.id_orden_trabajo);
                foreach (prod_rendiciones_fechas rendFecha in entGastos.rendFechas)
                {
                    detGastosDA.insertRendicionesFechas(rendFecha);
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void insertRendicionesFechas(int id_viaje, List<prod_rendiciones_fechas> rendFechas)
        {
            try
            {
                detGastosDA.limpiarRendicionesFechas(id_viaje);
                foreach (prod_rendiciones_fechas rendFecha in rendFechas)
                {
                    detGastosDA.insertRendicionesFechas(rendFecha);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public prod_detalle_gastos BuscarbyID(string id_viaje, string id_gasto)
        {
            try
            {
                prod_detalle_gastos prod_detalle_gastos = detGastosDA.BuscarbyID(id_viaje, id_gasto);
                prod_detalle_gastos.rendFechas = detGastosDA.BuscarRendicionesFechasbyID(id_viaje);
                prod_detalle_gastos.bloqFechas = detGastosDA.BuscarBloquedasFechasbyID(id_viaje);
                return prod_detalle_gastos;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string ActualizaEstado(string estado, string id)
        {
            try
            {
                return detGastosDA.ActualizaEstado(estado, id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Eliminar(string id_viaje, string id_gasto)
        {
            try
            {
                detGastosDA.Eliminar(id_viaje, id_gasto);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string insertDetalleRendicion(prod_detalle_rendicion entRendicion)
        {
            try
            {
                return detGastosDA.insertDetalleRendicion(entRendicion);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void EliminarRendicion(string id_viaje, string id_gasto)
        {
            try
            {
                detGastosDA.EliminarRendicion(id_viaje, id_gasto);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void prod_creaRendicionGastos(string id_viaje, int id_conductor)
        {
            try
            {
                detGastosDA.prod_creaRendicionGastos(id_viaje, id_conductor);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void prod_cerrarRendicionGastos(string id_viaje, int id_conductor)
        {
            try
            {
                detGastosDA.prod_cerrarRendicionGastos(id_viaje, id_conductor);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
