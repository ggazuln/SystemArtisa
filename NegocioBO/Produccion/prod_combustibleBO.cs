using Datos;
using Entidades;
using System;

namespace Negocio
{
    public class prod_combustibleBO
    {
        private prod_combustibleDA combustibleDA = new prod_combustibleDA();

        public string insertupdateCombustible(prod_combustible entCombustible)
        {
            try
            {
                return combustibleDA.insertupdateCombustible(entCombustible);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public prod_combustible_OC BuscarOCbyID(string id_combustible)
        {
            try
            {
                return combustibleDA.BucarOCbyId(id_combustible);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public prod_combustible BuscarbyID(string id_combustible)
        {
            try
            {
                return combustibleDA.BucarbyId(id_combustible);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public prod_valor_combustible valorCombustible()
        {
            try
            {
                new prod_valor_combustible();
                return combustibleDA.valorCombustible();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public prod_combustible CargaPorTipoCombus(string idOc, string idbodega)
        {
            try
            {
                return combustibleDA.CargaPorTipoCombus(idOc, idbodega);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
