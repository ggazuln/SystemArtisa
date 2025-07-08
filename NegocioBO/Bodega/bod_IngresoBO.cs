using Datos;
using Entidades;

namespace Negocio
{
    public class bod_IngresoBO
    {
        private bod_IngredoDA IngresoDA = new bod_IngredoDA();

        public bod_Ingreso Buscar(int idIngreso)
        {
            return IngresoDA.Buscar(idIngreso);
        }

        public void Actualizar(bod_Ingreso entIngreso)
        {
            IngresoDA.Actualizar(entIngreso);
        }

        public void CreaIngreso(out int idIngreso, bod_Ingreso ing)
        {
            IngresoDA.CreaIngreso(out idIngreso, ing);
        }

        public int BuscarbyOC(int idOc)
        {
            return IngresoDA.BuscarbyOC(idOc);
        }

        public void eliminarIngreso(int id)
        {
            IngresoDA.EliminarIngreso(id);
        }
    }
}
