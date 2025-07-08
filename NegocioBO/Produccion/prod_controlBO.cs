
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;
using Entidades;


namespace Negocio
{
    public class prod_controlBO
    {
        public void BuscarResumenProduccion(out int cant_sol_sinOT, out int cant_ot_sinRend, out int cant_fact_noEmit, out int cant_fact_noPag, out int cant_rend_sinFact)
        {

            cant_sol_sinOT = 0;
            cant_ot_sinRend = 0;
            cant_fact_noEmit = 0;
            cant_fact_noPag = 0;
            cant_rend_sinFact = 0;

            prod_controlDA resumen = new prod_controlDA();
            resumen.BuscarResumenProduccion(out cant_fact_noEmit, out cant_fact_noPag, out cant_ot_sinRend, out cant_sol_sinOT, out cant_rend_sinFact);




        }
    }
}
