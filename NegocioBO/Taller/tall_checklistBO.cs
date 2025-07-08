using Datos;
using Entidades;
using System.Collections.Generic;

namespace Negocio
{
    public class TallChecklistBO
    {
        private TallChecklist entCheck = new TallChecklist();

        private TallChecklistDa CheckDA = new TallChecklistDa();

        public TallChecklist BucarbyId(int id, int idbodega)
        {
            entCheck = CheckDA.BuscarbyId(id, idbodega);
            return entCheck;
        }

        public void InsUpCheck(TallChecklist entCheck)
        {
            CheckDA.InsUpCheck(entCheck);
        }

        public void InsUpObservConductor(string comentario, int numCheck, int tipo)
        {
            CheckDA.InsUpObservConductor(comentario, numCheck, tipo);
        }

        public void EliminarObsConductor(int id)
        {
            CheckDA.EliminarObsConductor(id);
        }

        public int InsUpCheckConductor(TallChecklist entCheck)
        {
            return CheckDA.InsUpCheckConductor(entCheck);
        }

        public IList<TallChecklist> getListadoCheckList(string desde, string hasta, string numCheck, string conductor, string camion, string rampla, string estado, int idbodega)
        {
            return CheckDA.GetListadoCheckList(desde, hasta, numCheck, conductor, camion, rampla, estado, idbodega);
        }

        public int ExisteCheckOT(int numCheck)
        {
            return CheckDA.ExisteCheckOt(numCheck);
        }
    }
}
