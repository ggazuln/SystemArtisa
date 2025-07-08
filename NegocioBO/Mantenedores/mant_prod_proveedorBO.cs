using Datos;
using Entidades;

namespace Negocio
{
    public class mant_prod_proveedorBO
    {
        private mant_prod_proveedorDA ProveedorDA = new mant_prod_proveedorDA();

        public mant_prod_proveedor Buscar(int idProveedor)
        {
            return ProveedorDA.Buscar(idProveedor);
        }

        public void Crear(mant_prod_proveedor proveedor)
        {
            ProveedorDA.insertupdateProveedor(proveedor);
        }
    }
}
