using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 

namespace Negocio 
{
    public class prod_tipo_gastoBO
    {

        prod_tipo_gastoDA GastoDA = new prod_tipo_gastoDA();
        public string insertupdateGastoOT(prod_tipo_gasto Gasto)
        {

            string mensaje = "";

            mensaje = GastoDA.insertupdateGastoOT(Gasto);

            return mensaje;

        }
      

    }
}
