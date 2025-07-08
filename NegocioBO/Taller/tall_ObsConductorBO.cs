using Datos;

namespace Entidades
{
    public class tall_ObsConductorBO
    {
        private tall_ObsConductorDA ObservacionDA = new tall_ObsConductorDA();

        public tall_ObsConductor BucarbyId(int id)
        {
            return ObservacionDA.BucarbyId(id);
        }

        public void IngresoHHTrabajadas(string hora, string empleado, string idtrabajo)
        {
            ObservacionDA.IngresoHHTrabajadas(hora, empleado, idtrabajo);
        }
    }
}
