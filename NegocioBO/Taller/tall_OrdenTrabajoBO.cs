using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Data;

namespace Negocio
{
    public class tall_OrdenTrabajoBO
    {
        private tall_OrdenTrabajoDA OrdenTrabajoDA = new tall_OrdenTrabajoDA();

        public tall_OrdenTrabajo BucarbyId(int id)
        {
            try
            {
                return OrdenTrabajoDA.BucarbyId(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int InsUpCheckOrdenTramajo(tall_OrdenTrabajo entOrdenTrabajo)
        {
            try
            {
                return OrdenTrabajoDA.InsUpCheckOrdenTrabajo(entOrdenTrabajo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IList<tall_OrdenTrabajo> getListadoOrdendeTrabajo(string desde, string hasta, string numOt, string tipoRequerimiento, string estado, string idcheck, string camion, string rampla, string centroCosto, int idbodega)
        {
            try
            {
                if (camion == "SELECCIONE..")
                    camion = "";
                if (rampla == "SELECCIONE..")
                    rampla = "";
                if (centroCosto == "SELECCIONE..")
                    centroCosto = "";

                return OrdenTrabajoDA.getListadoOrdendeTrabajo(desde, hasta, numOt, tipoRequerimiento, estado, idcheck, camion, rampla, centroCosto, idbodega);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IList<tall_OrdenTrabajo> getListadoOrdendeTrabajoDet(string desde, string hasta, string numOt, string tipoRequerimiento, string estado, string idcheck, string camion, string rampla, string centroCosto, int idbodega)
        {
            try
            {
                return OrdenTrabajoDA.getListadoOrdendeTrabajoDet(desde, hasta, numOt, tipoRequerimiento, estado, idcheck, camion, rampla, centroCosto, idbodega);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void IngrerDescripcionTrabajo(string trabajo)
        {
            try
            {
                OrdenTrabajoDA.IngresoDescripcionTrabajo(trabajo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void AbrirOrdenTrabajo(int trabajo)
        {
            try
            {
                OrdenTrabajoDA.AbrirOrdenTrabajo(trabajo);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void eliminarTrabajo(int id)
        {
            try
            {
                OrdenTrabajoDA.eliminarTrabajo(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static string RevisarEstadoEquipos(string dropCamion, string dropRampla, string cmbCentroCosto, string idbodega)
        {
            try
            {
                return new tall_OrdenTrabajoDA().RevisarEstadoEquipos(dropCamion, dropRampla, cmbCentroCosto, idbodega);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable buscarProductosOT(string salida)
        {
            return OrdenTrabajoDA.buscarProductoOT(salida);
        }
    }
}
