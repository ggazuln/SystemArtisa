using Datos;
using Entidades;
using System.Collections.Generic;

namespace Negocio
{
    public class mant_prod_centroCostoBO
    {
        private mant_prod_centroCostoDA CentroCostoDA = new mant_prod_centroCostoDA();

        public string insertupdate(mant_prod_centroCosto entCentroCosto)
        {
            return CentroCostoDA.insertupdate(entCentroCosto);
        }

        public mant_prod_centroCosto BucarbyId(int id)
        {
            return CentroCostoDA.BucarbyId(id);
        }

        public mant_prod_centroCosto BucarCentroCostobyNombre(string centroCosto)
        {
            return CentroCostoDA.BucarCentroCostobyNombre(centroCosto);
        }

        public mant_prod_centroCosto bucarCentroCostoTalle(int numSolicitud)
        {
            return CentroCostoDA.buscarCentroCostoTalle(numSolicitud);
        }

        public int obtenCentroCostoBodega(string idbodega)
        {
            return CentroCostoDA.obtenCentroCostoBodega(idbodega);
        }

        public IList<mant_prod_centroCosto> ObtenFaenas()
        {
            return CentroCostoDA.ObtenFaenas();
        }

        public void ObternerIdCentroCostoText(out string camion, out string ramp, out string centCosto, out string conductor, out string jefTaller, string cam, string rampl, string centroCosto, string cond, string jefeTaller)
        {
            CentroCostoDA.ObternerIdCentroCostoText(out camion, out ramp, out centCosto, out conductor, out jefTaller, cam, rampl, centroCosto, cond, jefeTaller);
        }
    }
}
