using Datos;
using Entidades;

namespace Negocio
{
    public class pro_mant_productosBO
    {

        pro_mant_productosDA ProductoDA = new pro_mant_productosDA();

        public string insertupdate(pro_mant_productos entRuta)
        {

            string mensaje = "";

            mensaje = ProductoDA.insertupdateRuta(entRuta);

            return mensaje;

        }
        public pro_mant_productos BucarbyNombre(string producto)
        {

            return ProductoDA.BucarbyNombre(producto);

        }

        public pro_mant_productos BucarbyId(int idproducto)
        {

            return ProductoDA.BucarbyId(idproducto);

        }

    }
}
