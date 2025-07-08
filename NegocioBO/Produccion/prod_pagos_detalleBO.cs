using Datos.Produccion;
using Entidades.Produccion;
using System;
using System.Collections.Generic;
using System.Data;

namespace Negocio
{
    public class prod_pagos_detalleBO
    {
        private prod_pagos_detalleDA pagosDetDA = new prod_pagos_detalleDA();

        public bool insertupdatePagosDetalle(prod_pagos_detalle entPagosDet)
        {
            try
            {
                return pagosDetDA.insertupdatePagosDetalle(entPagosDet);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<prod_pagos_detalle> BuscarbyID(string id_pago)
        {
            try
            {
                return pagosDetDA.BuscarByID(id_pago);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable ObtenerDetalleById(string id_pago)
        {
            try
            {
                return pagosDetDA.ObtenerDetalleById(id_pago);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
