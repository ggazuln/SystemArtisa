using Datos.Produccion;
using Entidades.Produccion;
using System;

namespace Negocio
{
    public class prod_pagosBO
    {
        private prod_pagosDA pagosDA = new prod_pagosDA();

        public string insertupdatePagos(prod_pagos entPagos)
        {
            try
            {
                return pagosDA.insertupdatePagos(entPagos);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public prod_pagos BuscarbyID(string id_pago)
        {
            try
            {
                return pagosDA.BucarbyId(id_pago);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
