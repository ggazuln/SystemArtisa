
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;
using Entidades;


namespace Negocio
{
    public class prod_facturacionBO
    {
        prod_facturacionDA FacturaDA = new prod_facturacionDA();
        prod_facturacion entFactura = new prod_facturacion();
        public string insertupdateFacturacion(prod_facturacion entFactura)
        {
            string mensaje = "";

            try
            {
                mensaje = FacturaDA.insertupdateFacturacion(entFactura);
            }
            catch (Exception error)
            {
                 return error.Message.ToString();

            }
            return mensaje;

        }



        public prod_facturacion BuscarbyidOT(int idOt)
        {
            //prod_facturacionDA FacturaDA = new prod_facturacionDA();
            //prod_facturacion entFactura = new prod_facturacion();

           return entFactura = FacturaDA.BucarbyIdOt(idOt);




        }

        public string insertarOrdenTrabajoFactura(int idOrden, int idfactura)
        {
            string mensaje = "";

            mensaje = FacturaDA.insertarOrdenTrabajoFactura(idOrden, idfactura);

            return mensaje;
        }
    }
}
