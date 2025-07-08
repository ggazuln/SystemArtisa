using Datos;
using Entidades;

namespace Negocio
{
    public class mant_prod_personalBO
    {
        private mant_prod_personalDA PersonalDA = new mant_prod_personalDA();

        public string insertupdatePersonal(mant_prod_personal entPersonal)
        {
            return PersonalDA.insertupdatePersonal(entPersonal);
        }

        public mant_prod_personal BucarbyId(int idPersonal)
        {
            return PersonalDA.BucarbyId(idPersonal);
        }

        public bool ValidaNombre(string nombre)
        {
            return PersonalDA.ValidaNombre(nombre);
        }

        public mant_prod_personal BucaryNombre(string nombre)
        {
            return PersonalDA.BucaryNombre(nombre);
        }
    }
}
