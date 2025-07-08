using Datos;
using Entidades;

namespace Negocio
{
    public class mant_prod_petroleoBO
    {
        private mant_prod_petroleoDA CentroCostoDA = new mant_prod_petroleoDA();

        public string insertupdate(mant_prod_petroleo entPetroleo)
        {
            return CentroCostoDA.insertupdate(entPetroleo);
        }

        public string delete(mant_prod_petroleo entPetroleo)
        {
            return CentroCostoDA.delete(entPetroleo);
        }
    }
}
