using Datos;
using Entidades;
using System.Data;

namespace Negocio
{
    public class fac_VentasBO
    {
        private fac_VentasDa VentasDA = new fac_VentasDa();

        public string NuevoNumVenta()
        {
            return VentasDA.NuevoNumVenta();
        }

        public int updateVenta(Ventas entVenta)
        {
            return VentasDA.updateVenta(entVenta);
        }

        public Ventas BuscarVentabyID(string numVenta)
        {
            return VentasDA.BuscarVentabyID(numVenta);
        }

        public int updateSoloVenta(Ventas entVenta)
        {
            return VentasDA.updateSoloVenta(entVenta);
        }

        public DataTable BuscarDetalleComprobanteVenta(int idVenta)
        {
            return VentasDA.BuscarDetalleComprobanteVenta(idVenta);
        }

        public void eliminarDetalle(string idAjuste)
        {
            VentasDA.eliminarDetalle(idAjuste);
        }
    }
}
