using Datos;
using Entidades;
using System;
using System.Data;

namespace Negocio
{
    public class ReportesBO
    {
        private ReportesDA ReportesDA = new ReportesDA();

        public DataTable ObtenerMovimientoBodega(string fechainicio, string fechafin, string salida, string ingreso, int bodega, string idcentrocosto, bool coningreso)
        {
            return ReportesDA.ObtenerMovimientoBodega(fechainicio, fechafin, salida, ingreso, bodega, idcentrocosto, coningreso);
        }

        public static DataTable ReporteComprasProveedor(string fechainicio, string fechafin)
        {
            return ReportesDA.ReporteComprasProveedor(fechainicio, fechafin);
        }

        public void CierreMesBodega(int mes, int modFecha)
        {
            try
            {
                ReportesDA.CierreMesBodega(mes, modFecha);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bod_estadoBodega ObtenerEstadoMes(string ano)
        {
            try
            {
                return ReportesDA.ObtenerEstadoMes(ano);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ReporteRendiciones(string desde, string hasta, string rut, string idbodega, string numviaje)
        {
            return ReportesDA.ReporteRendiciones(desde, hasta, rut, idbodega, numviaje);
        }

        public string fechaEncurso()
        {
            return ReportesDA.fechaEncurso();
        }

        public DataTable ReporteOrdenCompraNoCompletas(string desde, string hasta)
        {
            try
            {
                return ReportesDA.ReporteOrdenCompraNoCompletas(desde, hasta);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ReporteSolicitudes(string desde, string hasta, string tip)
        {
            try
            {
                return ReportesDA.ReporteSolicitudes(desde, hasta, tip);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ReporteCompras(string desde, string hasta)
        {
            try
            {
                return ReportesDA.ReporteCompras(desde, hasta);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
