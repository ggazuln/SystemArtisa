using Datos;
using Entidades;

namespace Negocio
{
    public class bod_AjusteIngresoBO
    {
        private bod_AjusteIngresoDA IngresoDA = new bod_AjusteIngresoDA();

        public void ActualizarAjuste(int Cantidad, int idingreso)
        {
            IngresoDA.ActualizarAjuste(Cantidad, idingreso);
        }

        public void BorrarAjuste(int idajuste)
        {
            IngresoDA.BorrarAjuste(idajuste);
        }

        public void Aprobar(string aprobo, string idingreso)
        {
            IngresoDA.Aprobar(aprobo, idingreso);
        }

        public void CrearAjuste(bod_AjusteIngreso entAjuste)
        {
            IngresoDA.CrearAjuste(entAjuste);
        }
    }
}
