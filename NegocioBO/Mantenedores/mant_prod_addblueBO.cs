using Datos;
using Entidades;

namespace Negocio
{
    public class mant_prod_addblueBO
    {
        private mant_prod_addblueDA CentroCostoDA = new mant_prod_addblueDA();

        public string insertupdate(mant_prod_addblue entAddBlue)
        {
            return CentroCostoDA.insertupdate(entAddBlue);
        }

        public string delete(mant_prod_addblue entAddBlue)
        {
            return CentroCostoDA.delete(entAddBlue);
        }
    }
}
