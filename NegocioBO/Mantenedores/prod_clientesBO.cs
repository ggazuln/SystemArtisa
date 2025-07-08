using Datos;
using Entidades;

namespace Negocio
{
    public class prod_clientesBO
    {
        private prod_clientesDA ClienteDA = new prod_clientesDA();

        public string insertupdateCliente(prod_clientes entCliente)
        {
            return ClienteDA.insertupdateCliente(entCliente);
        }

        public prod_clientes BucarbyId(int idCliente)
        {
            return ClienteDA.BucarbyId(idCliente);
        }

        public prod_clientes Bucarbynombre(string cliente)
        {
            return ClienteDA.Bucarbynombre(cliente);
        }
    }
}
