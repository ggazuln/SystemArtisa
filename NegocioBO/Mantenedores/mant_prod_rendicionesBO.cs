using Datos.Mantenedores;
using Entidades.Mantenedores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NegocioBO.Mantenedores
{
    public class mant_prod_rendicionesBO
    {
        mant_prod_rendicionesDA rendicionesDA = new mant_prod_rendicionesDA();
        public string insertupdate(mant_prod_rendiciones entRendicion)
        {

            string mensaje = "";
            //   CentroCostoDA = new mant_prod_centroCostoDA();
            mensaje = rendicionesDA.insertupdate(entRendicion);

            return mensaje;

        }

        public string delete(mant_prod_rendiciones entRendicion)
        {

            string mensaje = "";
            //   CentroCostoDA = new mant_prod_centroCostoDA();
            mensaje = rendicionesDA.delete(entRendicion);

            return mensaje;

        }
    }
}
