using Datos;
using Entidades;

namespace Negocio
{
    public class bod_ServiciosBO
    {
        private bod_ServiciosDA ServiciosDA = new bod_ServiciosDA();

        public bod_Servicios Buscar(int idServicios)
        {
            return ServiciosDA.Buscar(idServicios);
        }

        public void CreaServicios(out int idServicios, bod_Servicios ing)
        {
            ServiciosDA.CreaServicios(out idServicios, ing);
        }





        public int BuscarbyOC(int idOc)
        {
            return ServiciosDA.BuscarbyOC(idOc);
        }

        public int ServicioYaIngresado(int idOCDet)
        {
            return ServiciosDA.ServicioYaIngresado(idOCDet);
        }
    }
}
