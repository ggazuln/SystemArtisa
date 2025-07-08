using Datos;
using Entidades;
using System.Data;

namespace Negocio
{
    public class bod_detalleOrdenCompraBO
    {
        private bod_detalleOrdenCompraDA DetOrdenCompraDA = new bod_detalleOrdenCompraDA();

        public bod_detalleOrdenCompra BuscarbyidProductoidOC(int idProducto, int idOC)
        {
            return DetOrdenCompraDA.BuscarbyidProductoidOC(idProducto, idOC);
        }

        public bod_detalleOrdenCompra BuscarbyID(int idOCDet)
        {
            return DetOrdenCompraDA.BuscarbyID(idOCDet);
        }

        public void insupdateDetOrdenCompra(bod_detalleOrdenCompra entDetOrdenCompra)
        {
            DetOrdenCompraDA.insupdateDetOrdenCompra(entDetOrdenCompra);
        }

        public void Borrar(bod_detalleOrdenCompra entDetOrdenCompra)
        {
            DetOrdenCompraDA.Borrar(entDetOrdenCompra);
        }

        public DataTable BuscarpdfbyidProductoidOC(int IdOrdenCompra, int imprimir, int idbodega)
        {
            return DetOrdenCompraDA.BuscarpdfbyidProductoidOC(IdOrdenCompra, imprimir, idbodega);
        }
    }
}
