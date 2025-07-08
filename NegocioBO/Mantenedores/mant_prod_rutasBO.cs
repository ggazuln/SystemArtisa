using Datos;
using Entidades;
using System;

namespace Negocio
{
    public class mant_prod_rutasBO
    {
        private mant_prod_rutasDA RutaDA = new mant_prod_rutasDA();

        public string insertupdateRuta(mant_prod_rutas entRuta)
        {
            return RutaDA.insertupdateRuta(entRuta);
        }

        public string insertupdateRutaCliente(int idcliente, string ruta)
        {

            try
            {
                return RutaDA.insertupdateRutaCliente(idcliente, ruta);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public mant_prod_rutas BucarbyNombre(string ruta)
        {
            return RutaDA.BucarbyNombre(ruta);
        }

        public void asignaRutaCliente(mant_prod_rutas entRuta)
        {
            RutaDA.asignaRutaCliente(entRuta);
        }

        public mant_prod_rutas BucarbyId(int idRuta)
        {
            return RutaDA.BucarbyId(idRuta);
        }
    }
}
