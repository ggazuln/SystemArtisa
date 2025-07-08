using Datos.Produccion;
using Entidades;
using Entidades.Produccion;
using System;
using System.Collections.Generic;

namespace Negocio
{
    public class prod_rendiciones_anticiposBO
    {
        private prod_rendiciones_anticiposDA rendicionesAnticiposDA = new prod_rendiciones_anticiposDA();

        public string insertRendicionesAnticipos(prod_rendiciones_anticipos entOT)
        {
            try
            {
                return rendicionesAnticiposDA.insertRendicionesAnticipos(entOT);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string insertRendicionesAnticiposAprobador(prod_rendiciones_anticipos entOT)
        {
            try
            {
                return rendicionesAnticiposDA.insertRendicionesAnticiposAprobador(entOT);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public prod_rendiciones_anticipos BuscarbyID(string id)
        {
            try
            {
                return rendicionesAnticiposDA.BuscarbyID(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string NuevaCaja()
        {
            try
            {
                return rendicionesAnticiposDA.NuevaCaja();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Eliminar(string idPersonal, string idRendicion)
        {
            try
            {
                rendicionesAnticiposDA.Eliminar(idPersonal, idRendicion);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IList<prod_contabilidad> CargaDepositoDetalleVOU(string numcaja)
        {
            try
            {
                return rendicionesAnticiposDA.CargaDepositoDetalleVOU(numcaja);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IList<prod_contabilidad> CargaDepositoCabeceraVOU(string numcaja)
        {
            try
            {
                return rendicionesAnticiposDA.CargaDepositoCabeceraVOU(numcaja);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SolicitarDeposito(int idPersonal)
        {
            try
            {
                rendicionesAnticiposDA.SolicitarDeposito(idPersonal);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void EnviarPlanillaDeposito(int estado, string numcaja)
        {
            rendicionesAnticiposDA.EnviarPlanillaDeposito(estado, numcaja);
        }

        public void CambiarEstadoSolicitudDep(int idOCDetalle, int estado)
        {
            rendicionesAnticiposDA.CambiarEstadoSolicitudDep(idOCDetalle, estado);
        }

        public void EliminarSolDeposito(int idOCDetalle, int estado, string obs)
        {
            rendicionesAnticiposDA.EliminarSolDeposito(idOCDetalle, estado, obs);
        }
    }
}
