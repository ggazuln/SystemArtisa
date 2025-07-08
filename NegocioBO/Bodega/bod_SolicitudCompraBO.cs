using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;

namespace Negocio
{
    public class bod_SolicitudCompraBO
    {
        private bod_SolicitudCompraDA SolicitudCompraDA = new bod_SolicitudCompraDA();

        public int insertUpdate(bod_SolicitudCompra entSolicitud)
        {
            try
            {
                return SolicitudCompraDA.insertUpdate(entSolicitud);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Borrar(int iddetalle)
        {
            try
            {
                SolicitudCompraDA.Borrar(iddetalle);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bod_SolicitudCompra BuscarbyIDSolicitud(int idSolicitud)
        {
            try
            {
                return SolicitudCompraDA.BuscarbyIDSolicitud(idSolicitud);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string EliminarSolicitud(int idsolicitud, string observacion, string usuario)
        {
            return SolicitudCompraDA.EliminarSolicitud(idsolicitud, observacion, usuario);
        }

        public IList<bod_SolicitudCompra> getListadoSolicitudes(string desde, string hasta, string numSolicitud, string tipoSolicitud, string estado, string solicitadoPor, int pagina, out int cantRegistros, int filas, int idbodega)
        {
            return SolicitudCompraDA.getListadoSolicitudes(desde, hasta, numSolicitud, tipoSolicitud, estado, solicitadoPor, pagina, out cantRegistros, filas, idbodega);
        }

        public void CerrarSolicitud(string idsolicitud, string detalle)
        {
            SolicitudCompraDA.CerrarSolicitud(idsolicitud, detalle);
        }

        public DataTable bod_reporteSolicitudCompra(int mes, int ano, int idbodega, string tip)
        {
            try
            {
                return SolicitudCompraDA.bod_reporteSolicitudCompra(mes, ano, idbodega, tip);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable BuscarpdfbyidoC(int idOrdenCompra)
        {
            return SolicitudCompraDA.BuscarpdfbyidoC(idOrdenCompra);
        }
    }
}
