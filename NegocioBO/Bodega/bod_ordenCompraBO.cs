using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;

namespace Negocio
{
    public class bod_ordenCompraBO
    {
        private bod_ordenCompraDA OrdenCompraDA = new bod_ordenCompraDA();

        public bod_ordenCompra BuscarbyID(int idOrdenCompra)
        {
            try
            {
                return OrdenCompraDA.BuscarbyID(idOrdenCompra);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IList<bod_ordenCompra> getListadoOrdenCompra(string idbodega, string numOrdenCompra, string desde, string hasta, string numSolicitud, string tipoSolicitud, string estado, string solicitadoPor, int pagina, out int cantRegistros, int filas)
        {
            try
            {
                return OrdenCompraDA.getListadoOrdenCompra(idbodega, numOrdenCompra, desde, hasta, numSolicitud, tipoSolicitud, estado, solicitadoPor, pagina, out cantRegistros, filas);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void ActualizarOrdenCompra(int idordenCompra)
        {
            try
            {
                OrdenCompraDA.ActualizarOrdenCompra(idordenCompra);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void insUpdOrdenCompra(out int idCreado, bod_ordenCompra entOrdenCompra)
        {
            try
            {
                if (string.IsNullOrEmpty(entOrdenCompra.idCentrocosto))
                {
                    entOrdenCompra.idCentrocosto = "";
                }
                OrdenCompraDA = new bod_ordenCompraDA();
                OrdenCompraDA.insUpdOrdenCompra(out idCreado, entOrdenCompra);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void EnviaAproveedor(string idordencompra)
        {
            try
            {
                OrdenCompraDA.EnviaAproveedor(idordencompra);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void ActualizaFechaEnvio(int idordencompra, string fecha, string usuario)
        {
            try
            {
                OrdenCompraDA.ActualizaFechaEnvio(idordencompra, fecha, usuario);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable getListadoOrdenCompraDat(string idbodega, string numOrdenCompra, string desde, string hasta, string numSolicitud, string tipoSolicitud, string estado, string solicitadoPor, int pagina, out int cantRegistros, int filas)
        {
            try
            {
                return OrdenCompraDA.getListadoOrdenCompraDat(idbodega, numOrdenCompra, desde, hasta, numSolicitud, tipoSolicitud, estado, solicitadoPor, pagina, out cantRegistros, filas);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void CerrarOrdencompra(int idorndenCompra)
        {
            try
            {
                OrdenCompraDA.CerrarOrdencompra(idorndenCompra);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void FirmaDigital(int idorndenCompra, int estado, string user)
        {
            try
            {
                OrdenCompraDA.FirmaDigital(idorndenCompra, estado, user);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Bod_ReporteCompra(int mes, int idbodega, int ano)
        {
            try
            {
                return OrdenCompraDA.Bod_ReporteCompra(mes, idbodega, ano);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string BuscarProveedor(int idProveedor)
        {
            try
            {
                return OrdenCompraDA.BuscarProveedor(idProveedor);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable Bod_ReporteMovimiento(int mes, int ano)
        {
            try
            {
                return OrdenCompraDA.Bod_ReporteMovimiento(mes, ano);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void IngresaRechazo(string rechazo, string usuario, int idoc)
        {
            try
            {
                OrdenCompraDA.IngresarRechazo(rechazo, usuario, idoc);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void CierreAnticipado(bod_ordenCompra entOrdenCompra)
        {
            try
            {
                OrdenCompraDA.CierreAnticipado(entOrdenCompra);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
