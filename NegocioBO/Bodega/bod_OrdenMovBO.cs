using Datos;
using Entidades;

namespace Negocio
{
    public class bod_OrdenMovBO
    {
        private bod_ordenMovDA OrdenMovDA = new bod_ordenMovDA();

        public void ActualizarOrdenMovimiento(int p)
        {
            OrdenMovDA.ActualizarOrdenMovimiento(p);
        }

        public void ActualizarOrdenCompra(int p)
        {
            OrdenMovDA.ActualizarOrdenCompra(p);
        }

        public bod_OdenMov Buscar(string tipoDoc, int numSolicitud)
        {
            return OrdenMovDA.BuscarbynumSolicitud(tipoDoc, numSolicitud.ToString());
        }

        public void Actualizar(bod_OdenMov entOrdenMov)
        {
            OrdenMovDA.insUpdOrdenMov(entOrdenMov);
        }

        public bod_OdenMov BuscarbyID(int p)
        {
            return OrdenMovDA.BuscarbyId(p.ToString());
        }

        public int Creara(int p, int idCreado)
        {
            return OrdenMovDA.Creara(p, idCreado);
        }
    }
}
