using Datos;
using Entidades;
using System;

namespace Negocio
{
    public class bod_detalleSolicitudBO
    {
        private bod_detalleSolicitudDA DetSolicitudDA = new bod_detalleSolicitudDA();

        public bod_detalleSolicitud Buscar(int iddetalle)
        {
            return DetSolicitudDA.Buscar(iddetalle);
        }

        public void ActualizarCantidad(bod_detalleSolicitud entDetalleSolicitud)
        {
            try
            {
                DetSolicitudDA.ActualizarCantidad(entDetalleSolicitud);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string EliminarSolicitud(string idSolicitud, string idDetalle)
        {
            try
            {
                return DetSolicitudDA.EliminarSolicitud(idSolicitud, idDetalle);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bod_detalleSolicitud BuscarbycodPordidSol(string idproducto, string idSolicitud)
        {
            try
            {
                return DetSolicitudDA.BuscarbycodPordidSol(idproducto, idSolicitud);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void insUpdateDetalle(bod_detalleSolicitud entDetallSol)
        {
            try
            {
                DetSolicitudDA.insUpdateDetalle(entDetallSol);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void CrearSolOT(bod_detalleSolicitud entDetallSol)
        {
            try
            {
                DetSolicitudDA.CrearSolOT(entDetallSol);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool ExisteProductoenSolicitud(string CodProducto, string txtIdSol)
        {
            try
            {
                return DetSolicitudDA.ExisteProductoenSolicitud(CodProducto, txtIdSol);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
