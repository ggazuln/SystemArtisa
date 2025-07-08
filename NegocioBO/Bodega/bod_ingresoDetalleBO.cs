using Datos;
using Entidades;
using System.Collections.Generic;

namespace Negocio
{
    public class bod_ingresoDetalleBO
    {
        private bod_ingresoDetalleDA ingresoDetalleDA = new bod_ingresoDetalleDA();

        public void Crear(bod_IngresoDetalle entIngDet)
        {
            ingresoDetalleDA.Crear(entIngDet);
        }

        public bod_IngresoDetalle BuscarById(int idDetING)
        {
            return ingresoDetalleDA.BuscarById(idDetING);
        }

        public IList<bod_IngresoDetalle> getListaDetalle(int idDetING)
        {
            return ingresoDetalleDA.getListaDetalle(idDetING);
        }

        public bod_IngresoDetalle BuscarByIds(int idingreso, int idoc, int idproducto)
        {
            return ingresoDetalleDA.BuscarByIds(idingreso, idoc, idproducto);
        }

        public void Borrar(int id)
        {
            ingresoDetalleDA.Borrar(id);
        }

        public void Actualizar(bod_IngresoDetalle entIngDet)
        {
            ingresoDetalleDA.Actualizar(entIngDet);
        }

        public bool ExisteProductoenINGDetByOC(int Ingreso, int idOC, int idProducto)
        {
            return ingresoDetalleDA.ExisteProductoenINGDetByOC(Ingreso, idOC, idProducto);
        }
    }
}
