using Datos;
using Entidades;

namespace Negocio
{
    public class bod_DetalleOrdenMovBO
    {
        private bod_DetalleOrdenMovDA OrdenMovDA = new bod_DetalleOrdenMovDA();

        public bod_detalleOrdenMov BuscarbyID(int idOCDet)
        {
            return OrdenMovDA.BuscarbyId(idOCDet);
        }

        public bod_detalleOrdenMov BuscarbyidProductoidOC(int idproducto, int idOC)
        {
            return OrdenMovDA.BuscarbyidProductoidOC(idproducto, idOC);
        }

        public void Actualizar(bod_detalleOrdenMov entDetOrdebMov)
        {
            OrdenMovDA.Actualizar(entDetOrdebMov);
        }

        public void Crear(bod_detalleOrdenMov entDetOrdebMov)
        {
            OrdenMovDA.Crear(entDetOrdebMov);
        }

        public string ActualizarMovimiento(int cantidad, decimal valor, int id)
        {
            return OrdenMovDA.ActualizarMovimiento(cantidad, valor, id);
        }
    }
}
