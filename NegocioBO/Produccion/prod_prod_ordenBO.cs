using Datos;
using Entidades;
using System;

namespace Negocio
{
    public class prod_prod_ordenBO
    {
        private prod_orden_trabajoDA OrdenTrabajoDA = new prod_orden_trabajoDA();

        public string insertupdateOrdenTrabajo(prod_orden_trabajo entOT)
        {
            try
            {
                return OrdenTrabajoDA.insertupdateOrdenTrabajo(entOT);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public prod_orden_trabajo BuscarbyId(string idOT)
        {
            return OrdenTrabajoDA.BucarbyId(idOT);
        }

        public string AnularViaje(string idOT)
        {
            return OrdenTrabajoDA.AnularViaje(idOT);
        }


    }
}
