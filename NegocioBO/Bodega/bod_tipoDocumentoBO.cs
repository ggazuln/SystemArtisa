using Datos;
using Entidades;

namespace Negocio
{
    public class bod_tipoDocumentoBO
    {
        private bod_tipoDocumentoDA tipoDocumentoDA = new bod_tipoDocumentoDA();

        public bod_tipoDocumento BuscarbyID(int idtipoDoc)
        {
            return tipoDocumentoDA.BuscarbyID(idtipoDoc);
        }
    }
}
